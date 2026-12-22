using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ArenaCue { Summon, Arrow, Cannon, Impact, Fireball, Heal, Collapse, Victory, Defeat, Draw }

public class ArenaAudio : MonoBehaviour
{
    public static ArenaAudio Instance { get; private set; }
    [SerializeField, Range(0, 1)] private float musicVolume = 0.32f;
    [SerializeField, Range(0, 1)] private float effectsVolume = 0.65f;
    private AudioSource music, effects;
    private readonly Dictionary<ArenaCue, AudioClip> clips = new Dictionary<ArenaCue, AudioClip>();
    private readonly Dictionary<ArenaCue, float> lastPlay = new Dictionary<ArenaCue, float>();
    private static Sprite pixel;

    private void Awake()
    {
        Instance = this;
        music = gameObject.AddComponent<AudioSource>();
        effects = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        music.volume = musicVolume;
        effects.volume = effectsVolume;
        music.clip = Resources.Load<AudioClip>("ArenaSound/ArenaLoop");
        foreach (ArenaCue cue in System.Enum.GetValues(typeof(ArenaCue)))
            clips[cue] = Resources.Load<AudioClip>("ArenaSound/" + cue);
        if (music.clip != null) music.Play();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Play(ArenaCue cue)
    {
        float now = Time.unscaledTime;
        if (lastPlay.TryGetValue(cue, out float last) && now - last < 0.06f) return;
        lastPlay[cue] = now;
        if (clips.TryGetValue(cue, out AudioClip clip) && clip != null)
            effects.PlayOneShot(clip);
    }

    public void Finish(string result)
    {
        music.Stop();
        Play(result == "VICTORY" ? ArenaCue.Victory :
             result == "DEFEAT" ? ArenaCue.Defeat : ArenaCue.Draw);
    }

    public void Burst(Vector3 point, ArenaCue cue, SpriteRenderer layer)
    {
        Play(cue);
        if (pixel == null)
        {
            Texture2D tex = Texture2D.whiteTexture;
            pixel = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f), tex.width);
        }
        StartCoroutine(Scatter(point, cue, layer));
    }

    private IEnumerator Scatter(Vector3 point, ArenaCue cue, SpriteRenderer layer)
    {
        bool rubble = cue == ArenaCue.Collapse;
        int count = rubble ? 12 : 6;
        float duration = rubble ? 0.52f : 0.20f;
        var root = new GameObject("HitFX");
        root.transform.SetParent(transform, true);
        var pieces = new SpriteRenderer[count];
        var velocities = new Vector3[count];
        for (int i = 0; i < count; i++)
        {
            var piece = new GameObject("Pixel");
            piece.transform.SetParent(root.transform);
            piece.transform.position = point;
            piece.transform.localScale = Vector3.one * (rubble ? 0.10f : 0.055f);
            pieces[i] = piece.AddComponent<SpriteRenderer>();
            pieces[i].sprite = pixel;
            pieces[i].color = rubble ? Color.Lerp(Color.gray, new Color(0.75f, 0.53f, 0.3f), Random.value)
                                     : Color.Lerp(Color.yellow, Color.white, Random.value);
            if (layer != null) pieces[i].sortingLayerID = layer.sortingLayerID;
            pieces[i].sortingOrder = 32001;
            velocities[i] = Random.insideUnitCircle.normalized * Random.Range(0.8f, 2f);
        }
        for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            for (int i = 0; i < count; i++)
                pieces[i].transform.position = point + velocities[i] * elapsed
                    + Vector3.down * elapsed * elapsed * 2f;
            yield return null;
        }
        Destroy(root);
    }
}
