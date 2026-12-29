using System;
using System.Collections.Generic;
using System.IO;
using Spine;
using UnityEngine;
using UnityEngine.Rendering;

public class ZeusSpinePetInstance
{
    private static readonly int[] QUAD_TRIS = new int[] { 0, 1, 2, 2, 3, 0 };

    private class ResourcesTextureLoader : TextureLoader
    {
        private readonly string _baseDir;
        public int LoadedCount = 0;
        public string LastMissingPath = "";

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
                LoadedCount++;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                page.width = tex.width;
                page.height = tex.height;
            }
            else
            {
                LastMissingPath = resPath;
            }
            page.rendererObject = tex;
        }

        public void Unload(object texture) { }
    }

    private static Material _baseTemplateMat;

    private Atlas _atlas;
    private SkeletonData _skelData;
    private Skeleton _skeleton;
    private Spine.AnimationState _animState;
    private RenderTexture _rt;
    private CommandBuffer _cmd;
    private float[] _worldVerts = new float[4096];
    private float _fitScale = 0.0030f;
    private float _offsetX = 0f;
    private float _offsetY = -0.58f;
    private string _currentAnim = "";
    private bool _ready = false;
    private int _lastRenderFrame = -1;

    private class DrawBatch
    {
        public Texture2D tex;
        public Material mat;
        public Mesh mesh;
        public readonly List<Vector3> verts = new List<Vector3>(256);
        public readonly List<Vector2> uvs = new List<Vector2>(256);
        public readonly List<Color> cols = new List<Color>(256);
        public readonly List<int> tris = new List<int>(512);
    }
    private readonly List<DrawBatch> _batches = new List<DrawBatch>(8);
    private readonly Dictionary<Texture2D, Material> _matCache = new Dictionary<Texture2D, Material>(8);

    public string PetKey { get; private set; }
    public int Tier { get; private set; }
    public bool IsReady { get { return _ready && _rt != null; } }
    public RenderTexture Texture { get { return _rt; } }
    public string LastError { get; private set; }

    private static Material GetBaseMaterial()
    {
        if (_baseTemplateMat != null) return _baseTemplateMat;
        try
        {
            Material cm = Canvas.GetDefaultCanvasMaterial();
            if (cm != null)
            {
                _baseTemplateMat = cm;
                return _baseTemplateMat;
            }
        }
        catch { }

        string[] cands = new string[] { "UI/Default", "Sprites/Default", "Unlit/Transparent", "Hidden/Internal-Colored" };
        for (int i = 0; i < cands.Length; i++)
        {
            Shader s = Shader.Find(cands[i]);
            if (s != null)
            {
                _baseTemplateMat = new Material(s);
                _baseTemplateMat.hideFlags = HideFlags.HideAndDontSave;
                return _baseTemplateMat;
            }
        }
        return null;
    }

    private Material GetMaterialForTex(Texture2D tex)
    {
        Material m;
        if (_matCache.TryGetValue(tex, out m) && m != null) return m;
        Material baseMat = GetBaseMaterial();
        if (baseMat == null) return null;
        m = new Material(baseMat);
        m.hideFlags = HideFlags.HideAndDontSave;
        m.mainTexture = tex;
        m.color = Color.white;
        _matCache[tex] = m;
        return m;
    }

    public ZeusSpinePetInstance(string petKey, int tier, int rtSize = 384)
    {
        PetKey = petKey;
        Tier = tier;
        LastError = "";
        LoadFromResources(petKey, tier, rtSize);
    }

    private void LoadFromResources(string petKey, int tier, int rtSize)
    {
        try
        {
            if (GetBaseMaterial() == null) { LastError = "NO_MAT"; return; }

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
            if (jsonAsset == null || atlasAsset == null) { LastError = "NO_RES"; return; }

            ResourcesTextureLoader loader = new ResourcesTextureLoader(baseDir);
            using (StringReader sr = new StringReader(atlasAsset.text))
            {
                _atlas = new Atlas(sr, baseDir, loader);
            }
            if (loader.LoadedCount == 0) { LastError = "NO_TEX:" + loader.LastMissingPath; return; }

            SkeletonJson sj = new SkeletonJson(_atlas);
            sj.Scale = 1f;
            using (StringReader sr = new StringReader(jsonAsset.text))
            {
                _skelData = sj.ReadSkeletonData(sr);
            }
            if (_skelData == null) { LastError = "NO_SKEL"; return; }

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
            _cmd = new CommandBuffer();
            _cmd.name = "ZeusSpinePet_" + petKey;
            _ready = true;
        }
        catch (Exception e)
        {
            Exception root = e.InnerException ?? e;
            string msg = (root.GetType().Name + ":" + (root.Message ?? "")).Replace("\n", " ");
            if (msg.Length > 60) msg = msg.Substring(0, 60);
            LastError = "ERR:" + e.GetType().Name + "|" + msg;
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
            _fitScale = 0.96f / maxDim;
            _offsetX = -(minX + maxX) * 0.5f * _fitScale;
            _offsetY = -0.58f - minY * _fitScale;
        }
        else
        {
            _fitScale = 0.0030f;
            _offsetX = 0f;
            _offsetY = -0.58f;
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
        if (!_ready || _rt == null || _cmd == null) return;
        if (UnityEngine.Event.current != null && UnityEngine.Event.current.type != UnityEngine.EventType.Repaint) return;
        if (_lastRenderFrame == Time.frameCount) return;
        _lastRenderFrame = Time.frameCount;
        if (!_rt.IsCreated()) _rt.Create();

        _animState.Update(dt);
        _animState.Apply(_skeleton);
        _skeleton.ScaleX = flipX ? -1f : 1f;
        _skeleton.ScaleY = 1f;
        _skeleton.UpdateWorldTransform();

        for (int b = 0; b < _batches.Count; b++)
        {
            _batches[b].verts.Clear();
            _batches[b].uvs.Clear();
            _batches[b].cols.Clear();
            _batches[b].tris.Clear();
        }
        int usedBatches = 0;
        DrawBatch cur = null;

        var drawOrder = _skeleton.DrawOrder;
        float sr = _skeleton.R, sg = _skeleton.G, sb = _skeleton.B, sa = _skeleton.A;
        float fMinX = 999999f, fMaxX = -999999f, fMinY = 999999f, fMaxY = -999999f;
        bool hasBounds = false;

        for (int i = 0; i < drawOrder.Count; i++)
        {
            Slot slot = drawOrder.Items[i];
            Attachment att = slot.Attachment;
            if (att == null) continue;

            Texture2D tex = null;
            float[] uvs = null;
            int[] tris = null;
            int vertCount = 0;
            float ar = 1f, ag = 1f, ab = 1f, aa = 1f;

            if (att is RegionAttachment ra)
            {
                AtlasRegion reg = ra.RendererObject as AtlasRegion;
                if (reg == null || reg.page == null) continue;
                tex = reg.page.rendererObject as Texture2D;
                if (tex == null) continue;
                ra.ComputeWorldVertices(slot.Bone, _worldVerts, 0, 2);
                vertCount = 4;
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
                vertCount = wl / 2;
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

            if (cur == null || cur.tex != tex)
            {
                if (usedBatches >= _batches.Count)
                {
                    DrawBatch nb = new DrawBatch();
                    nb.mesh = new Mesh();
                    nb.mesh.MarkDynamic();
                    nb.mesh.hideFlags = HideFlags.HideAndDontSave;
                    _batches.Add(nb);
                }
                cur = _batches[usedBatches++];
                cur.tex = tex;
                cur.mat = GetMaterialForTex(tex);
                if (cur.mat == null) continue;
            }

            int baseIdx = cur.verts.Count;
            Color col = new Color(cr, cg, cb, ca);
            for (int v = 0; v < vertCount; v++)
            {
                int vi = v * 2;
                float wx = _worldVerts[vi];
                float wy = _worldVerts[vi + 1];
                if (wx < fMinX) fMinX = wx;
                if (wx > fMaxX) fMaxX = wx;
                if (wy < fMinY) fMinY = wy;
                if (wy > fMaxY) fMaxY = wy;
                hasBounds = true;
                float u = uvs[vi];
                float vv = 1f - uvs[vi + 1];
                cur.verts.Add(new Vector3(wx, wy, 0f));
                cur.uvs.Add(new Vector2(u, vv));
                cur.cols.Add(col);
            }
            for (int t = 0; t < tris.Length; t++)
            {
                cur.tris.Add(baseIdx + tris[t]);
            }
        }

        // Dynamic auto-keep-in-frame
        float useScale = _fitScale;
        float useOffX = flipX ? -_offsetX : _offsetX;
        float useOffY = _offsetY;
        if (hasBounds)
        {
            float nxMin = useOffX + fMinX * useScale;
            float nxMax = useOffX + fMaxX * useScale;
            float nyMin = useOffY + fMinY * useScale;
            float nyMax = useOffY + fMaxY * useScale;
            if (nxMin < -0.95f || nxMax > 0.95f || nyMin < -0.95f || nyMax > 0.95f)
            {
                float curW = fMaxX - fMinX;
                float curH = fMaxY - fMinY;
                float curMax = (float)System.Math.Max(curW, curH);
                if (curMax > 10f)
                {
                    float fit = 1.82f / curMax;
                    if (fit < useScale) useScale = fit;
                }
                useOffX = -(fMinX + fMaxX) * 0.5f * useScale;
                useOffY = -(fMinY + fMaxY) * 0.5f * useScale;
            }
        }

        for (int b = 0; b < usedBatches; b++)
        {
            var vl = _batches[b].verts;
            for (int k = 0; k < vl.Count; k++)
            {
                Vector3 p = vl[k];
                vl[k] = new Vector3(useOffX + p.x * useScale, useOffY + p.y * useScale, 0f);
            }
        }

        Matrix4x4 proj = GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(-1f, 1f, -1f, 1f, -10f, 10f), false);

        _cmd.Clear();
        _cmd.SetRenderTarget(_rt);
        _cmd.ClearRenderTarget(false, true, Color.clear);
        _cmd.SetViewProjectionMatrices(Matrix4x4.identity, proj);

        for (int b = 0; b < usedBatches; b++)
        {
            DrawBatch db = _batches[b];
            if (db.tris.Count == 0 || db.mat == null) continue;
            db.mesh.Clear();
            db.mesh.SetVertices(db.verts);
            db.mesh.SetUVs(0, db.uvs);
            db.mesh.SetColors(db.cols);
            db.mesh.SetTriangles(db.tris, 0);
            _cmd.DrawMesh(db.mesh, Matrix4x4.identity, db.mat, 0, 0);
        }
        RenderTexture prevRT = RenderTexture.active;
        try { Graphics.ExecuteCommandBuffer(_cmd); }
        finally { RenderTexture.active = prevRT; }
    }

    public void Dispose()
    {
        _ready = false;
        if (_cmd != null) { _cmd.Release(); _cmd = null; }
        if (_rt != null) { _rt.Release(); UnityEngine.Object.Destroy(_rt); _rt = null; }
        for (int i = 0; i < _batches.Count; i++)
        {
            if (_batches[i].mesh != null) UnityEngine.Object.Destroy(_batches[i].mesh);
        }
        _batches.Clear();
        foreach (var kv in _matCache)
        {
            if (kv.Value != null) UnityEngine.Object.Destroy(kv.Value);
        }
        _matCache.Clear();
    }
}
