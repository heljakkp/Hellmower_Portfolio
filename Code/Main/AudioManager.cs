using System.Collections.Generic;
using Godot;

namespace Hellmower
{
    public partial class AudioManager : Node
    {
        public static AudioManager Instance { get; private set; }

        [Export]
        public float fadeOutDuration = 2f;

        [Export]
        public float fadeInDuration = 1f;

        private Dictionary<Config.StageThemeMusic, AudioStreamPlayer> _musicDictionary = new();

        private AudioStreamPlayer _currentMusic;
        private AudioStreamPlayer _silentMusic;

        //private AudioStreamPlayer _currentThemeMusic;

        private AudioStreamPlayer _mainThemePlayer;
        private AudioStreamPlayer _interludePlayer;
        private AudioStreamPlayer _stageTheme1Player;
        private AudioStreamPlayer _stageTheme2Player;
        private AudioStreamPlayer _stageTheme3Player;
        private AudioStreamPlayer _stageTheme4Player;
        private AudioStreamPlayer _stageTheme5Player;
        private AudioStreamPlayer _stageTheme6Player;
        private AudioStreamPlayer _stageTheme7Player;
        private AudioStreamPlayer _stageTheme8Player;
        private AudioStreamPlayer _stageTheme9Player;
        private AudioStreamPlayer _shootSoundPlayer1;
        private AudioStreamPlayer _reloadSoundPlayer1;
        private AudioStreamPlayer _reloadSoundPlayer2;
        private AudioStreamPlayer _reloadSoundPlayer3;
        private AudioStreamPlayer _barfSoundPlayer;
        private AudioStreamPlayer _jumpSoundPlayer;
        private AudioStreamPlayer _boostSoundPlayer;
        private AudioStreamPlayer _meleeSoundPlayer1;
        private AudioStreamPlayer _meleeSoundPlayer2;
        private AudioStreamPlayer _meleeSoundPlayer3;
        private AudioStreamPlayer _raimoDeathSoundPlayer;
        private AudioStreamPlayer _engineSoundPlayer;
        private AudioStreamPlayer _accelerationSoundPlayer;
        private AudioStreamPlayer _enemyDeathSoundPlayer1;
        private AudioStreamPlayer _enemyDeathSoundPlayer2;
        private AudioStreamPlayer _enemyDeathSoundPlayer3;
        private AudioStreamPlayer _buttonSoundPlayer;
        private AudioStreamPlayer _explosionSoundPlayer;
        private AudioStreamPlayer _diveBombSoundPlayer;
        private AudioStreamPlayer _bombDropSoundPlayer;
        private AudioStreamPlayer _hitSoundPlayer;
        private AudioStreamPlayer _upgradeSoundPlayer;
        private AudioStreamPlayer _1upSoundPlayer;

        public override void _Ready()
        {
            // foreach (var child in GetTree().Root.GetChildren())
            // {
            //     if (child is AudioManager am)
            //     {
            //         Instance = am;
            //         GD.Print($"AudioManager: Initialization completed");
            //         break;
            //     }
            // }

            Instance = this;

            _mainThemePlayer = GetNodeOrNull<AudioStreamPlayer>("MainThemePlayer");
            _interludePlayer = GetNodeOrNull<AudioStreamPlayer>("InterludePlayer");
            _stageTheme1Player = GetNodeOrNull<AudioStreamPlayer>("StageTheme1Player");
            _stageTheme2Player = GetNodeOrNull<AudioStreamPlayer>("StageTheme2Player");
            _stageTheme3Player = GetNodeOrNull<AudioStreamPlayer>("StageTheme3Player");
            _stageTheme4Player = GetNodeOrNull<AudioStreamPlayer>("StageTheme4Player");
            _stageTheme5Player = GetNodeOrNull<AudioStreamPlayer>("StageTheme5Player");
            _stageTheme6Player = GetNodeOrNull<AudioStreamPlayer>("StageTheme6Player");
            _stageTheme7Player = GetNodeOrNull<AudioStreamPlayer>("StageTheme7Player");
            _stageTheme8Player = GetNodeOrNull<AudioStreamPlayer>("StageTheme8Player");
            _stageTheme9Player = GetNodeOrNull<AudioStreamPlayer>("StageTheme9Player");
            _shootSoundPlayer1 = GetNodeOrNull<AudioStreamPlayer>("ShootSoundPlayer1");
            _reloadSoundPlayer1 = GetNodeOrNull<AudioStreamPlayer>("ReloadSoundPlayer1");
            _reloadSoundPlayer2 = GetNodeOrNull<AudioStreamPlayer>("ReloadSoundPlayer2");
            _reloadSoundPlayer3 = GetNodeOrNull<AudioStreamPlayer>("ReloadSoundPlayer3");
            _barfSoundPlayer = GetNodeOrNull<AudioStreamPlayer>("BarfSoundPlayer");
            _jumpSoundPlayer = GetNodeOrNull<AudioStreamPlayer>("JumpSoundPlayer");
            _boostSoundPlayer = GetNodeOrNull<AudioStreamPlayer>("BoostSoundPlayer");
            _raimoDeathSoundPlayer = GetNodeOrNull<AudioStreamPlayer>("RaimoDeathSoundPlayer");
            _engineSoundPlayer = GetNodeOrNull<AudioStreamPlayer>("EngineSoundPlayer");
            _accelerationSoundPlayer = GetNodeOrNull<AudioStreamPlayer>("AccelerationSoundPlayer");
            _enemyDeathSoundPlayer1 = GetNodeOrNull<AudioStreamPlayer>("EnemyDeathSoundPlayer1");
            _enemyDeathSoundPlayer2 = GetNodeOrNull<AudioStreamPlayer>("EnemyDeathSoundPlayer2");
            _enemyDeathSoundPlayer3 = GetNodeOrNull<AudioStreamPlayer>("EnemyDeathSoundPlayer3");
            _buttonSoundPlayer = GetNodeOrNull<AudioStreamPlayer>("ButtonSoundPlayer");
            _explosionSoundPlayer = GetNodeOrNull<AudioStreamPlayer>("ExplosionSoundPlayer");
            _diveBombSoundPlayer = GetNodeOrNull<AudioStreamPlayer>("DiveBombSoundPlayer");
            _bombDropSoundPlayer = GetNodeOrNull<AudioStreamPlayer>("BombDropSoundPlayer");
            _hitSoundPlayer = GetNodeOrNull<AudioStreamPlayer>("HitSoundPlayer");
            _meleeSoundPlayer1 = GetNodeOrNull<AudioStreamPlayer>("MeleeSoundPlayer1");
            _meleeSoundPlayer2 = GetNodeOrNull<AudioStreamPlayer>("MeleeSoundPlayer2");
            _meleeSoundPlayer3 = GetNodeOrNull<AudioStreamPlayer>("MeleeSoundPlayer3");
            _upgradeSoundPlayer = GetNodeOrNull<AudioStreamPlayer>("UpgradeSoundPlayer");
            _1upSoundPlayer = GetNodeOrNull<AudioStreamPlayer>("1upSoundPlayer");

            _musicDictionary.Add(Config.StageThemeMusic.MainTheme, _mainThemePlayer);
            _musicDictionary.Add(Config.StageThemeMusic.Interlude, _interludePlayer);
            _musicDictionary.Add(Config.StageThemeMusic.Theme1, _stageTheme1Player);
            _musicDictionary.Add(Config.StageThemeMusic.Theme2, _stageTheme2Player);
            _musicDictionary.Add(Config.StageThemeMusic.Theme3, _stageTheme3Player);
            _musicDictionary.Add(Config.StageThemeMusic.Theme4, _stageTheme4Player);
            _musicDictionary.Add(Config.StageThemeMusic.Theme5, _stageTheme5Player);
            _musicDictionary.Add(Config.StageThemeMusic.Theme6, _stageTheme6Player);
            _musicDictionary.Add(Config.StageThemeMusic.Theme7, _stageTheme7Player);
            _musicDictionary.Add(Config.StageThemeMusic.Theme8, _stageTheme8Player);
            _musicDictionary.Add(Config.StageThemeMusic.Theme9, _stageTheme9Player);
        }

        public override void _ExitTree()
        {
            if (Instance == this)
                Instance = null;
        }

        /*
                public void StopThemeMusic()
                {
                    _currentThemeMusic.Stop();
                }
        */
        public void PlayThemeMusic(Config.StageThemeMusic music, bool crossFadeEnabled = false)
        {
            GD.Print("PlayThemeMusic called.");
            ListPlayingMusic();
            if (_currentMusic == null)
            {
                // First time starting music.
                GD.Print("Playing music for first time: " + music);
                _currentMusic = _musicDictionary[music];
                _currentMusic.Play();
                return;
            }

            if (crossFadeEnabled)
            {
                CrossFadeLevelMusic(music);
            }
            else
            {
                if (_silentMusic != null)
                {
                    _silentMusic.Stop();
                    _silentMusic.VolumeDb = 0;
                }
                _currentMusic.Stop();
                _currentMusic.VolumeDb = 0;
                _currentMusic = _musicDictionary[music];
                _currentMusic.Play();
            }
        }

        public async void CrossFadeLevelMusic(Config.StageThemeMusic to)
        {
            GD.Print($"Cross fading from current {_currentMusic.Name} to new {to}");
            ;
            AudioStreamPlayer fadeInPlayer = _musicDictionary[to];

            // Guard against a case when trying to fade in a music that's already playing.
            if (_currentMusic == fadeInPlayer)
                return;

            if (_silentMusic != fadeInPlayer)
            {
                // Checking against a case where the existing silent player is the same as the one that's being faded
                // in. If the fade in music is already playing in the silent player, just continue. Otherwise
                // reset the player to beginning and set to silent.
                GD.Print($"Fading in a new song " + fadeInPlayer.Name);
                fadeInPlayer.VolumeDb = -30;
                fadeInPlayer.Play();
                if (_silentMusic != _currentMusic && _silentMusic != null)
                {
                    GD.Print("Silent music is being reset.");
                    // Check for a case where silent music is about to be dropped from tracking. For example music 1
                    // is silent, music 2 is playing and game is fading in music 3. Now music 2 will become silent,
                    // music 3 current and music 1 will be stopped and reset completely.
                    _silentMusic.Stop();
                    _silentMusic.VolumeDb = 0;
                }
            }

            Tween tween = GetTree().CreateTween();
            tween.Parallel().TweenProperty(_currentMusic, "volume_db", -30, fadeOutDuration);
            tween.Parallel().TweenProperty(fadeInPlayer, "volume_db", 0, fadeInDuration);
            await ToSignal(tween, Tween.SignalName.Finished);
            tween.Dispose();
            _silentMusic = _currentMusic;
            _currentMusic = fadeInPlayer;
            GD.Print(
                "After tweening current music: "
                    + _currentMusic.Name
                    + " silent music "
                    + _silentMusic.Name
            );
            GD.Print("Crossfade finished.");
            ListPlayingMusic();
        }

        private void ListPlayingMusic()
        {
            foreach (AudioStreamPlayer player in _musicDictionary.Values)
            {
                if (player.IsPlaying())
                {
                    GD.Print("Player " + player.Name + " is playing at volume " + player.VolumeDb);
                }
            }
        }

        /*
        public void PlayThemeMusic(Config.StageThemeMusic theme)
        {
            if (_currentThemeMusic != null)
            {
                StopThemeMusic();
            }
            switch (theme)
            {
                case Config.StageThemeMusic.None:
                    GD.Print("PlayThemeMusic called on None");
                    break;
                case Config.StageThemeMusic.MainTheme:
                    GD.Print("Playing MainTheme");
                    PlayMainTheme();
                    _currentThemeMusic = _mainThemePlayer;
                    break;
                case Config.StageThemeMusic.Interlude:
                    GD.Print("Playing Interlude");
                    PlayInterlude();
                    _currentThemeMusic = _interludePlayer;
                    break;
                case Config.StageThemeMusic.Theme1:
                    GD.Print("Playing StageTheme1");
                    PlayStageTheme1();
                    _currentThemeMusic = _stageTheme1Player;
                    break;
                case Config.StageThemeMusic.Theme2:
                    GD.Print("Playing StageTheme2");
                    PlayStageTheme2();
                    _currentThemeMusic = _stageTheme2Player;
                    break;
                case Config.StageThemeMusic.Theme3:
                    GD.Print("Playing StageTheme3");
                    PlayStageTheme3();
                    _currentThemeMusic = _stageTheme3Player;
                    break;
                case Config.StageThemeMusic.Theme4:
                    GD.Print("Playing StageTheme4");
                    PlayStageTheme4();
                    _currentThemeMusic = _stageTheme4Player;
                    break;
                case Config.StageThemeMusic.Theme5:
                    GD.Print("Playing StageTheme5");
                    PlayStageTheme5();
                    _currentThemeMusic = _stageTheme5Player;
                    break;
                case Config.StageThemeMusic.Theme6:
                    GD.Print("Playing StageTheme6");
                    PlayStageTheme6();
                    _currentThemeMusic = _stageTheme6Player;
                    break;
                case Config.StageThemeMusic.Theme7:
                    GD.Print("Playing StageTheme7");
                    PlayStageTheme7();
                    _currentThemeMusic = _stageTheme7Player;
                    break;
                case Config.StageThemeMusic.Theme8:
                    GD.Print("Playing StageTheme8");
                    PlayStageTheme8();
                    _currentThemeMusic = _stageTheme8Player;
                    break;
                case Config.StageThemeMusic.Theme9:
                    GD.Print("Playing StageTheme9");
                    PlayStageTheme9();
                    _currentThemeMusic = _stageTheme9Player;
                    break;
            }
        }

        */

        #region players

        public void PlayMainTheme()
        {
            _mainThemePlayer.Play();
        }

        public void PlayInterlude()
        {
            _interludePlayer.Play();
        }

        public void PlayStageTheme1()
        {
            _stageTheme1Player.Play();
        }

        public void PlayStageTheme2()
        {
            _stageTheme2Player.Play();
        }

        public void PlayStageTheme3()
        {
            _stageTheme3Player.Play();
        }

        public void PlayStageTheme4()
        {
            _stageTheme4Player.Play();
        }

        public void PlayStageTheme5()
        {
            _stageTheme5Player.Play();
        }

        public void PlayStageTheme6()
        {
            _stageTheme6Player.Play();
        }

        public void PlayStageTheme7()
        {
            _stageTheme7Player.Play();
        }

        public void PlayStageTheme8()
        {
            _stageTheme8Player.Play();
        }

        public void PlayStageTheme9()
        {
            _stageTheme9Player.Play();
        }

        public void PlayShootSound1()
        {
            _shootSoundPlayer1.Play();
        }

        public void PlayReloadSound1()
        {
            _reloadSoundPlayer1.Play();
        }

        public void PlayReloadSound2()
        {
            _reloadSoundPlayer2.Play();
        }

        public void PlayReloadSound3()
        {
            _reloadSoundPlayer3.Play();
        }

        public void PlayUpShootSound()
        {
            _barfSoundPlayer.Play();
        }

        public void PlayJumpSound()
        {
            _jumpSoundPlayer.Play();
        }

        public void PlayBoostSound()
        {
            _boostSoundPlayer.Play();
        }

        public void PlayMeleeSound1()
        {
            _meleeSoundPlayer1.Play();
        }

        public void PlayMeleeSound2()
        {
            _meleeSoundPlayer2.Play();
        }

        public void PlayMeleeSound3()
        {
            _meleeSoundPlayer3.Play();
        }

        public void PlayRaimoDeathSound()
        {
            _raimoDeathSoundPlayer.Play();
        }

        public void PlayEngineSound()
        {
            _engineSoundPlayer.Play();
        }

        public void KillEngineSound()
        {
            _engineSoundPlayer.Stop();
        }

        public void PlayAccelerationSound()
        {
            _accelerationSoundPlayer.Play();
        }

        public void PlayEnemyDeathSound1()
        {
            _enemyDeathSoundPlayer1.Play();
        }

        public void PlayEnemyDeathSound2()
        {
            _enemyDeathSoundPlayer2.Play();
        }

        public void PlayEnemyDeathSound3()
        {
            _enemyDeathSoundPlayer3.Play();
        }

        public void PlayButtonSound()
        {
            _buttonSoundPlayer.Play();
        }

        public void PlayExplosionSound()
        {
            _explosionSoundPlayer.Play();
        }

        public void PlayDiveBombSound()
        {
            _diveBombSoundPlayer.Play();
        }

        public void PlayBombDropSound()
        {
            _bombDropSoundPlayer.Play();
        }

        public void PlayHitSound()
        {
            _hitSoundPlayer.Play();
        }

        public void PlayUpgradeSound()
        {
            _upgradeSoundPlayer.Play();
        }

        public void Play1upSound()
        {
            _1upSoundPlayer.Play();
        }

        #endregion

        /*
        public async void CrossFadeLevelMusic(
            Config.StageThemeMusic from,
            Config.StageThemeMusic to
        )
        {
            var fromPlayer = _musicDictionary[from];
            var toPlayer = _musicDictionary[to];
            toPlayer.VolumeDb = -30;
            toPlayer.Play();
            Tween tween = GetTree().CreateTween();
            tween.Parallel().TweenProperty(fromPlayer, "volume_db", -30, fadeOutDuration);
            tween.TweenProperty(toPlayer, "volume_db", 0, fadeInDuration);
            await ToSignal(tween, Tween.SignalName.Finished);
            tween.Dispose();
        }
        */

        public void StopMusic(Config.StageThemeMusic from, Config.StageThemeMusic to)
        {
            var fromPlayer = _musicDictionary[from];
            var toPlayer = _musicDictionary[to];
            fromPlayer.Stop();
            toPlayer.Stop();
        }

        public async void ResetStageMusic(Config.StageThemeMusic from, Config.StageThemeMusic to)
        {
            var fromPlayer = _musicDictionary[from];
            var toPlayer = _musicDictionary[to];
            if (fromPlayer.VolumeDb != 0)
            {
                fromPlayer.VolumeDb = -30;
                Tween tween = GetTree().CreateTween();
                tween.Parallel().TweenProperty(toPlayer, "volume_db", -30, fadeOutDuration);
                tween.TweenProperty(fromPlayer, "volume_db", 0, fadeInDuration);
                await ToSignal(tween, Tween.SignalName.Finished);
                tween.Dispose();
            }
            else
                return;
        }
    }
}
