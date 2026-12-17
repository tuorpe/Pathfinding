using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Audiomanager : SingletonMonoBehaviour<Audiomanager>
{
    
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioClip fringeTileSound;
    [SerializeField] private AudioClip routeTileSound;
    [Header("Audio Settings")]
    [SerializeField] private int audioClipPoolSize = 5; // Number of Audiosouces to have in the pool
    [SerializeField] private int maxSimultaneous = 3; // Maximum number of AudioSources playing at the same time
    [SerializeField] private float minIntervalSameClip = 0.1f; // Minimum time between playing the same clip
    [SerializeField, Range(0.01f, 0.5f)] private float pitchvariation = 0.3f; // Random pitch range for variety

    private readonly List<AudioSource> _pool = new List<AudioSource>();
    private readonly Dictionary<AudioClip, float> _lastPlayTime = new Dictionary<AudioClip, float>();
    private MapEditor _mapEditor;

    private void Awake()
    {
        for (int i = 0; i < audioClipPoolSize; i++)
        {
            var audioSource = new GameObject($"PooledAudioSource_{i}");
            audioSource.transform.SetParent(transform);
            var src = audioSource.AddComponent<AudioSource>();
            src.playOnAwake = false;
            _pool.Add(src);
        }
    }

    private void Start()
    {
        Astar.Instance.TileUpdated += OnTileUpdated;
    }

    // Update is called once per frame
    private void Update()
    {
        
    }
    
    private void OnTileUpdated(Astar.TileType tileType)
    {
        switch (tileType)
        {
            case Astar.TileType.Visited:
                // Play sound for visited tile
                break;
            case Astar.TileType.Fringe:
                // Play sound for fringe tile
                PlayClip(fringeTileSound);
                break;
            case Astar.TileType.Path:
                // Play sound for path tile
                PlayClip(routeTileSound);
                break;
            default:
                break;
        }
    }
    
    private void PlayClip(AudioClip clip)
    {
        if(!clip)
            return;
        var now = Time.time;
        
        // 1. Prevent the same clip from being played too frequently
        if (_lastPlayTime.TryGetValue(clip, out var lastTime) && (now - lastTime) < minIntervalSameClip)
        {
            return;
        }
        
        // 2. Count how many AudioSources are currently playing
        var activeCount = 0;
        AudioSource freeSource = null;
        var oldestSource = _pool[0];
        
        foreach (var source in _pool)
        {
            if (source.isPlaying)
            {
                activeCount++;
                if (source.time > oldestSource.time)
                {
                    oldestSource = source;
                }
            }
            else if (!freeSource)
            {
                freeSource = source;
            }
        }
        
        // 3. If there are too many active AudioSources, don't play the clip
        if (activeCount >= maxSimultaneous)
            return;
        
        // 4. Select a free source (or the oldest one if the pool is full)
        AudioSource target = freeSource ?? oldestSource;
        
        _lastPlayTime[clip] = now;
        target.clip = clip;
        target.pitch = Random.Range(1-pitchvariation, 1+pitchvariation);
        target.time = 0f;
        target.Play();
    }
    
    private void OnButtonClicked()
    {
        PlayClip(buttonClickSound);
    }

    private void OnEnable()
    {
        _mapEditor = FindFirstObjectByType<MapEditor>();
        if(!_mapEditor)
            return;
        _mapEditor.OnButtonClicked += OnButtonClicked;
    }

    private void OnDisable()
    {
        _mapEditor.OnButtonClicked -= OnButtonClicked;
    }
}
