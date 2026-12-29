using System;
using System.Collections.Generic;
using System.IO;
using Spine;
using UnityEngine;

// Pure Unity 6 (6000.x) runtime renderer for official spine-csharp 3.8.99.
// Loads .json + .atlas.txt + .png directly from Assets/Resources/ZeusBattlePets/<petKey>/tier_<N>/
// and renders 60 FPS bone/mesh animations into a transparent RenderTexture for mGraphics/OnGUI.
public class ZeusSpinePetInstance
{
    private class ResourcesTextureLoader : TextureLoader
    {
        private readonly string _baseDir;
        public readonly List<Texture2D> LoadedTextures = new List<Texture2D>();

        public ResourcesTextureLoader(string baseDir)
        {
            _baseDir = baseDir;
        }

        public void Load(AtlasPage page, string path)
        {
            string nameNoExt = Path.GetFileNameWithoutExtension(path);
            string resPath = _baseDir + "/" + nameNoExt;
            Texture2D tex = Resources.Load<Texture2D>(resPath);
            if (tex != null)
            {
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                LoadedTextures.Add(tex);
                page.width = tex.width;
                page.height = tex.height;
            }
            page.rendererObject = tex;
        }

        public void Unload(object texture) { }
    }

    private static Material _matAlpha;
    private static Material _matAdditive;

    private Atlas _atlas;
    private SkeletonData _skelData;
    private Skeleton _skeleton;
    private Spine.AnimationState _animState;
    private RenderTexture _rt;
    private float[] _worldVerts = new float[2048];
    private float _fitScale = 0.0024f;
    private float _offsetY = 0.14f;
    private string _currentAnim = "";
    private bool _ready = false;

    public string PetKey { get; private set; }
    public int Tier { get; private set; }
    public bool IsReady { get { return _ready && _rt != null; } }
    public RenderTexture Texture { get { return _rt; } }

    private static void EnsureMaterials()
    {
        if (_matAlpha == null)
        {
            Shader sh = Shader.Find("Sprites/Default");
            if (sh == null) sh = Shader.Find("UI/Default");
            if (sh == null) sh = Shader.Find("Unlit/Transparent");
            if (sh != null)
            {
                _matAlpha = new Material(sh);
                _matAlpha.hideFlags = HideFlags.HideAndDontSave;
            }
        }
        if (_matAdditive == null)
        {
            Shader sh = Shader.Find("Sprites/Default");
            if (sh == null) sh = Shader.Find("UI/Default");
            if (sh != null)
            {
                _matAdditive = new Material(sh);
                _matAdditive.hideFlags = HideFlags.HideAndDontSave;
            }
        }
    }

    public ZeusSpinePetInstance(string petKey, int tier, int rtSize = 256)
    {
        PetKey = petKey;
        Tier = tier;
        LoadFromResources(petKey, tier, rtSize);
    }

    private void LoadFromResources(string petKey, int tier, int rtSize)
    {
        try
        {
            EnsureMaterials();
            // Fallback downward if requested tier folder does not exist
            string baseDir = null;
            TextAsset jsonAsset = null;
            TextAsset atlasAsset = null;
            for (int t = tier; t >= 0; t--)
            {
                string cand = "ZeusBattlePets/" + petKey + "/tier_" + t;
                TextAsset ja = Resources.Load<TextAsset>(cand + "/skeleton");
                TextAsset aa = Resources.Load<TextAsset>(cand + "/skeleton.atlas");
                if (ja != null && aa != null)
                {
                    baseDir = cand;
                    jsonAsset = ja;
                    atlasAsset = aa;
                    Tier = t;
                    break;
                }
            }
            if (jsonAsset == null || atlasAsset == null) return;

            ResourcesTextureLoader loader = new ResourcesTextureLoader(baseDir);
            using (StringReader sr = new StringReader(atlasAsset.text))
            {
                _atlas = new Atlas(sr, baseDir, loader);
            }
            SkeletonJson sj = new SkeletonJson(_atlas);
            sj.Scale = 1f;
            using (StringReader sr = new StringReader(jsonAsset.text))
            {
                _skelData = sj.ReadSkeletonData(sr);
            }
            if (_skelData == null) return;

            _skeleton = new Skeleton(_skelData);
            _skeleton.SetToSetupPose();
            _skeleton.UpdateWorldTransform();

            AnimationStateData stateData = new AnimationStateData(_skelData);
            stateData.DefaultMix = 0.14f;
            _animState = new Spine.AnimationState(stateData);

            PlayAnim("daiji", true);
            _animState.Update(0.01f);
            _animState.Apply(_skeleton);
            _skeleton.UpdateWorldTransform();
            ComputeAutoFit();

            _rt = new RenderTexture(rtSize, rtSize, 0, RenderTextureFormat.ARGB32);
            _rt.antiAliasing = 1;
            _rt.filterMode = FilterMode.Bilinear;
            _rt.Create();
            _ready = true;
        }
        catch (Exception e)
        {
            Debug.LogWarning("[ZeusSpinePet] Load failed for " + petKey + " tier " + tier + ": " + e.Message);
            _ready = false;
        }
    }

    private void ComputeAutoFit()
    {
        float minX = 99999f, maxX = -99999f, minY = 99999f, maxY = -99999f;
        var drawOrder = _skeleton.DrawOrder;
        for (int i = 0; i < drawOrder.Count; i++)
        {
            Slot slot = drawOrder.Items[i];
            Attachment att = slot.Attachment;
            if (att == null) continue;
            int vc = 0;
            if (att is RegionAttachment ra)
            {
                ra.ComputeWorldVertices(slot.Bone, _worldVerts, 0, 2);
                vc = 4;
            }
            else if (att is MeshAttachment ma)
            {
                int wl = ma.WorldVerticesLength;
                if (wl > _worldVerts.Length) _worldVerts = new float[wl + 256];
                ma.ComputeWorldVertices(slot, 0, wl, _worldVerts, 0, 2);
                vc = wl / 2;
            }
            for (int v = 0; v < vc; v++)
            {
                float x = _worldVerts[v * 2];
                float y = _worldVerts[v * 2 + 1];
                if (x < minX) minX = x;
                if (x > maxX) maxX = x;
                if (y < minY) minY = y;
                if (y > maxY) maxY = y;
            }
        }
        float w = maxX - minX;
        float h = maxY - minY;
        float maxDim = (float)System.Math.Max(w, h);
        if (maxDim > 20f && maxDim < 8000f)
        {
            _fitScale = 0.66f / maxDim;
            _offsetY = 0.16f - minY * _fitScale;
        }
        else
        {
            _fitScale = 0.0022f;
            _offsetY = 0.16f;
        }
    }

    public bool HasAnim(string name)
    {
        return _skelData != null && _skelData.FindAnimation(name) != null;
    }

    public void PlayAnim(string name, bool loop)
    {
        if (_animState == null || _skelData == null) return;
        if (loop && _currentAnim == name) return;
        if (_skelData.FindAnimation(name) == null)
        {
            if (_skelData.FindAnimation("daiji") != null) name = "daiji";
            else if (_skelData.Animations.Count > 0) name = _skelData.Animations.Items[0].Name;
            else return;
        }
        _currentAnim = name;
        _animState.SetAnimation(0, name, loop);
        if (!loop && _skelData.FindAnimation("daiji") != null)
        {
            _animState.AddAnimation(0, "daiji", true, 0f);
        }
    }

    public void StepAndRender(float dt, bool flipX)
    {
        if (!_ready || _rt == null || _matAlpha == null) return;
        if (!_rt.IsCreated()) _rt.Create();

        _animState.Update(dt);
        _animState.Apply(_skeleton);
        _skeleton.ScaleX = flipX ? -1f : 1f;
        _skeleton.ScaleY = 1f;
        _skeleton.UpdateWorldTransform();

        RenderTexture prevRT = RenderTexture.active;
        RenderTexture.active = _rt;
        GL.PushMatrix();
        GL.LoadOrtho();
        GL.Clear(true, true, Color.clear);

        var drawOrder = _skeleton.DrawOrder;
        float sr = _skeleton.R, sg = _skeleton.G, sb = _skeleton.B, sa = _skeleton.A;

        for (int i = 0; i < drawOrder.Count; i++)
        {
            Slot slot = drawOrder.Items[i];
            Attachment att = slot.Attachment;
            if (att == null) continue;

            Texture2D tex = null;
            float[] uvs = null;
            int[] tris = null;
            float ar = 1f, ag = 1f, ab = 1f, aa = 1f;

            if (att is RegionAttachment ra)
            {
                AtlasRegion reg = ra.RendererObject as AtlasRegion;
                if (reg == null || reg.page == null) continue;
                tex = reg.page.rendererObject as Texture2D;
                if (tex == null) continue;
                ra.ComputeWorldVertices(slot.Bone, _worldVerts, 0, 2);
                uvs = ra.UVs;
                tris = QUAD_TRIS;
                ar = ra.R; ag = ra.G; ab = ra.B; aa = ra.A;
            }
            else if (att is MeshAttachment ma)
            {
                AtlasRegion reg = ma.RendererObject as AtlasRegion;
                if (reg == null || reg.page == null) continue;
                tex = reg.page.rendererObject as Texture2D;
                if (tex == null) continue;
                int wl = ma.WorldVerticesLength;
                if (wl > _worldVerts.Length) _worldVerts = new float[wl + 256];
                ma.ComputeWorldVertices(slot, 0, wl, _worldVerts, 0, 2);
                uvs = ma.UVs;
                tris = ma.Triangles;
                ar = ma.R; ag = ma.G; ab = ma.B; aa = ma.A;
            }
            else continue;

            float cr = sr * slot.R * ar;
            float cg = sg * slot.G * ag;
            float cb = sb * slot.B * ab;
            float ca = sa * slot.A * aa;
            if (ca <= 0.005f) continue;

            Material mat = _matAlpha;
            mat.mainTexture = tex;
            mat.SetPass(0);

            GL.Begin(GL.TRIANGLES);
            GL.Color(new Color(cr, cg, cb, ca));
            for (int t = 0; t < tris.Length; t++)
            {
                int vi = tris[t] * 2;
                float vx = 0.5f + _worldVerts[vi] * _fitScale;
                float vy = _offsetY + _worldVerts[vi + 1] * _fitScale;
                float u = uvs[vi];
                float v = 1f - uvs[vi + 1];
                GL.TexCoord2(u, v);
                GL.Vertex3(vx, vy, 0f);
            }
            GL.End();
        }

        GL.PopMatrix();
        RenderTexture.active = prevRT;
    }

    public void Dispose()
    {
        _ready = false;
        if (_rt != null)
        {
            _rt.Release();
            UnityEngine.Object.Destroy(_rt);
            _rt = null;
        }
    }

    private static readonly int[] QUAD_TRIS = new int[] { 0, 1, 2, 2, 3, 0 };
}
