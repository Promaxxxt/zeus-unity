using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Spine;

public class ZeusSpinePetInstance : IDisposable
{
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

    private class UnityTextureLoader : TextureLoader
    {
        private readonly string _resDir;
        public readonly List<Texture2D> loadedTextures = new List<Texture2D>();

        public UnityTextureLoader(string resDir)
        {
            _resDir = resDir;
        }

        public void Load(AtlasPage page, string path)
        {
            string baseName = path;
            int slash = baseName.LastIndexOf('/');
            if (slash >= 0) baseName = baseName.Substring(slash + 1);
            int dot = baseName.LastIndexOf('.');
            if (dot >= 0) baseName = baseName.Substring(0, dot);

            Texture2D tex = Resources.Load<Texture2D>(_resDir + "/" + baseName);
            if (tex == null) tex = Resources.Load<Texture2D>(_resDir + "/skeleton");
            if (tex != null)
            {
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                loadedTextures.Add(tex);
                page.rendererObject = tex;
                page.width = tex.width;
                page.height = tex.height;
            }
        }

        public void Unload(object texture) { }
    }

    private static readonly int[] QUAD_TRIS = new int[] { 0, 1, 2, 2, 3, 0 };

    private Atlas _atlas;
    private SkeletonData _skeletonData;
    private Skeleton _skeleton;
    private AnimationStateData _stateData;
    private Spine.AnimationState _animState;
    private RenderTexture _rt;
    private CommandBuffer _cmd;
    private readonly Dictionary<Texture2D, Material> _matCache = new Dictionary<Texture2D, Material>();
    private readonly List<DrawBatch> _batches = new List<DrawBatch>();
    private float[] _worldVerts = new float[2048];

    private float _fitScale = 0.0040f;
    private float _offsetX = 0f;
    private float _footY = 0f;
    private string _currentAnim = "";
    private bool _disposed = false;

    public bool IsReady { get; private set; }
    public string LastError { get; private set; }
    public Texture Texture { get { return _rt; } }
    public float RenderScaleMult { get; private set; }
    public float FootFrac { get { return 0.5f + 0.41f / (RenderScaleMult > 0.1f ? RenderScaleMult : 1.0f); } }
    public float ActiveAnimDuration { get; private set; }

    public ZeusSpinePetInstance(string petKey, int tier, int rtSize = 448)
    {
        IsReady = false;
        LastError = "";
        RenderScaleMult = 1.0f;
        try
        {
            string resDir = "";
            TextAsset atlasAsset = null;
            TextAsset jsonAsset = null;
            for (int tryT = tier; tryT >= 0; tryT--)
            {
                string cand = "ZeusBattlePets/" + petKey + "/tier_" + tryT;
                TextAsset a = Resources.Load<TextAsset>(cand + "/skeleton.atlas");
                TextAsset j = Resources.Load<TextAsset>(cand + "/skeleton");
                if (a != null && j != null)
                {
                    resDir = cand;
                    atlasAsset = a;
                    jsonAsset = j;
                    break;
                }
            }
            if (atlasAsset == null || jsonAsset == null)
            {
                LastError = "MissingRes:" + resDir;
                return;
            }

            UnityTextureLoader loader = new UnityTextureLoader(resDir);
            using (var sr = new System.IO.StringReader(atlasAsset.text))
            {
                _atlas = new Atlas(sr, "", loader);
            }

            SkeletonJson skJson = new SkeletonJson(_atlas);
            skJson.Scale = 1f;
            using (var sr = new System.IO.StringReader(jsonAsset.text))
            {
                _skeletonData = skJson.ReadSkeletonData(sr);
            }

            _skeleton = new Skeleton(_skeletonData);
            _skeleton.SetToSetupPose();
            _stateData = new AnimationStateData(_skeletonData);
            _stateData.DefaultMix = 0.14f;
            _animState = new Spine.AnimationState(_stateData);

            _rt = new RenderTexture(rtSize, rtSize, 0, RenderTextureFormat.ARGB32);
            _rt.antiAliasing = 1;
            _rt.filterMode = FilterMode.Bilinear;
            _rt.wrapMode = TextureWrapMode.Clamp;
            _rt.Create();

            _cmd = new CommandBuffer();
            _cmd.name = "ZeusSpinePet";

            PlayAnim("daiji", true);
            _animState.Update(0.05f);
            _animState.Apply(_skeleton);
            _skeleton.UpdateWorldTransform();
            ComputeAutoFit();

            IsReady = true;
        }
        catch (Exception ex)
        {
            LastError = ex.GetType().Name + ":" + ex.Message;
            IsReady = false;
        }
    }

    private static bool IsEffectSlot(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        string n = name.ToLowerInvariant();
        return n.Contains("shadow") || n.Contains("yinying") || n.Contains("yy")
            || n.Contains("eff") || n.Contains("fx") || n.Contains("tx")
            || n.Contains("guang") || n.Contains("glow") || n.Contains("light")
            || n.Contains("smoke") || n.Contains("dust") || n.Contains("aura");
    }

    private void ComputeAutoFit()
    {
        float minX = 999999f, maxX = -999999f, minY = 999999f, maxY = -999999f;
        float bodyMinX = 999999f, bodyMaxX = -999999f, bodyMinY = 999999f, bodyMaxY = -999999f;
        var drawOrder = _skeleton.DrawOrder;
        for (int i = 0; i < drawOrder.Count; i++)
        {
            Slot slot = drawOrder.Items[i];
            Attachment att = slot.Attachment;
            if (att == null) continue;
            bool isFx = IsEffectSlot(slot.Data != null ? slot.Data.Name : "");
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
                if (!isFx)
                {
                    if (x < bodyMinX) bodyMinX = x;
                    if (x > bodyMaxX) bodyMaxX = x;
                    if (y < bodyMinY) bodyMinY = y;
                    if (y > bodyMaxY) bodyMaxY = y;
                }
            }
        }
        if (maxX > minX && maxY > minY)
        {
            bool hasBody = (bodyMaxX > bodyMinX && bodyMaxY > bodyMinY);
            float bw = hasBody ? (bodyMaxX - bodyMinX) : (maxX - minX);
            float bh = hasBody ? (bodyMaxY - bodyMinY) : (maxY - minY);
            float maxDim = (float)System.Math.Max(bw, bh);
            if (maxDim < 20f) maxDim = 220f;
            // Cap _fitScale at 0.0046f so compact pets never blow up oversized
            float rawScale = 1.36f / maxDim;
            _fitScale = (rawScale > 0.0062f) ? 0.0062f : rawScale;
            float cx = hasBody ? (bodyMinX + bodyMaxX) * 0.5f : (minX + maxX) * 0.5f;
            _offsetX = -cx * _fitScale;
            float fy = hasBody ? bodyMinY : minY;
            if (fy < -24f && maxY > 100f) fy = -8f;
            _footY = fy;
        }
        else
        {
            _fitScale = 0.0040f;
            _offsetX = 0f;
            _footY = 0f;
        }
    }

    public void PlayAnim(string animName, bool loop)
    {
        if (_animState == null || _skeletonData == null) return;
        if (loop && _currentAnim == animName) return;

        Spine.Animation anim = _skeletonData.FindAnimation(animName);
        if (anim == null) anim = _skeletonData.FindAnimation("daiji");
        if (anim == null && _skeletonData.Animations.Count > 0) anim = _skeletonData.Animations.Items[0];
        if (anim == null) return;

        _currentAnim = anim.Name;
        ActiveAnimDuration = anim.Duration;
        TrackEntry entry = _animState.SetAnimation(0, anim, loop);
        if (!loop && anim.Name != "daiji")
        {
            Spine.Animation idle = _skeletonData.FindAnimation("daiji");
            if (idle != null) _animState.AddAnimation(0, idle, true, 0f);
        }
    }

    private Material GetMaterialForTex(Texture2D tex)
    {
        Material mat;
        if (_matCache.TryGetValue(tex, out mat) && mat != null) return mat;
        Material baseMat = Canvas.GetDefaultCanvasMaterial();
        if (baseMat == null) return null;
        mat = new Material(baseMat);
        mat.mainTexture = tex;
        mat.hideFlags = HideFlags.HideAndDontSave;
        _matCache[tex] = mat;
        return mat;
    }

    public void StepAndRender(float dt, bool flipX)
    {
        if (!IsReady || _disposed || _rt == null) return;
        if (dt < 0.0001f) dt = 0.016f;
        if (dt > 0.05f) dt = 0.05f;

        _animState.Update(dt);
        _animState.Apply(_skeleton);
        _skeleton.ScaleX = flipX ? -1f : 1f;
        _skeleton.ScaleY = 1f;
        _skeleton.UpdateWorldTransform();

        TrackEntry curTrack = _animState.GetCurrent(0);
        string activeName = (curTrack != null && curTrack.Animation != null) ? curTrack.Animation.Name : _currentAnim;
        bool isUlt = (activeName == "Tuyet_chieu");
        bool isAtk = (activeName == "Danh_thuong");
        bool isCombat = (isUlt || isAtk);
        RenderScaleMult = isUlt ? 2.8f : (isAtk ? 2.2f : 1.0f);

        for (int i = 0; i < _batches.Count; i++)
        {
            _batches[i].verts.Clear();
            _batches[i].uvs.Clear();
            _batches[i].cols.Clear();
            _batches[i].tris.Clear();
        }

        int usedBatches = 0;
        DrawBatch cur = null;

        var drawOrder = _skeleton.DrawOrder;
        float sr = _skeleton.R, sg = _skeleton.G, sb = _skeleton.B, sa = _skeleton.A;
        float fMinX = 999999f, fMaxX = -999999f, fMinY = 999999f, fMaxY = -999999f;
        float bMinX = 999999f, bMaxX = -999999f, bMinY = 999999f, bMaxY = -999999f;
        bool hasBounds = false;
        bool hasBody = false;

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

            bool isFx = IsEffectSlot(slot.Data != null ? slot.Data.Name : "");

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
                if (!isFx)
                {
                    if (wx < bMinX) bMinX = wx;
                    if (wx > bMaxX) bMaxX = wx;
                    if (wy < bMinY) bMinY = wy;
                    if (wy > bMaxY) bMaxY = wy;
                    hasBody = true;
                }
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

        // Auto-expand RenderScaleMult if full FX bounds (fMinX..fMaxX, fMinY..fMaxY) exceed the RenderTexture edge!
        if (isCombat && hasBounds)
        {
            float maxMult = isUlt ? 3.8f : 2.6f;
            float baseOffX = flipX ? -_offsetX : _offsetX;
            float fxMaxExtentX = (float)System.Math.Max(System.Math.Abs(baseOffX + fMinX * _fitScale), System.Math.Abs(baseOffX + fMaxX * _fitScale));
            float fxTopY = (-0.82f - _footY * _fitScale) + fMaxY * _fitScale;
            float fxBotY = (-0.82f - _footY * _fitScale) + fMinY * _fitScale;
            float fxMaxExtentY = (float)System.Math.Max(System.Math.Abs(fxTopY), System.Math.Abs(fxBotY));
            float needMult = (float)System.Math.Max((double)fxMaxExtentX, (double)fxMaxExtentY) / 0.90f;
            if (needMult > RenderScaleMult)
            {
                RenderScaleMult = (needMult > maxMult) ? maxMult : needMult;
            }
        }

        float invMult = 1.0f / RenderScaleMult;
        float useScale = _fitScale * invMult;
        float useOffX = (flipX ? -_offsetX : _offsetX) * invMult;
        float groundNy = -0.82f / RenderScaleMult;
        float useOffY = groundNy - _footY * useScale;

        // Track actual Pet BODY center (both X and Y) and clamp inside [-0.52, +0.52] WITHOUT EVER SHRINKING!
        // Guarantees Pet NEVER disappears off-canvas even when Quan_Vu/Sieu_Nhan/Cho_Doi leaps 1300..2700px!
        if (hasBounds)
        {
            float cx = hasBody ? (bMinX + bMaxX) * 0.5f : (fMinX + fMaxX) * 0.5f;
            float cy = hasBody ? (bMinY + bMaxY) * 0.5f : (fMinY + fMaxY) * 0.5f;
            float nbx = useOffX + cx * useScale;
            float nby = useOffY + cy * useScale;
            float cLim = isUlt ? 0.62f : 0.54f;
            if (nbx < -cLim) useOffX += (-cLim - nbx);
            else if (nbx > cLim) useOffX += (cLim - nbx);
            if (nby < -cLim) useOffY += (-cLim - nby);
            else if (nby > cLim) useOffY += (cLim - nby);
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
        if (_disposed) return;
        _disposed = true;
        IsReady = false;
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
