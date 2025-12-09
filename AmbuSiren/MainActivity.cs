using Android.App;
using Android.Hardware.Camera2;
using Android.Media;
using Android.OS;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Threading;

namespace AmbuSiren
{
    [Activity(Label = "AmbuSiren", Icon = "@drawable/ic_launcher", MainLauncher = true)]
    public class MainActivity : Activity
    {
        private Button wailButton, yelpButton, tone3Button, ambuWarnButton, otoGlidaButton, stopButton, flashlightButton, airhornButton;
        private SoundPool soundPool;
        private Dictionary<int, int> soundIds; // Store sound IDs for sirens
        private int airhornSoundId;
        private CameraManager cameraManager;
        private string cameraId;
        private bool isFlashOn = false;
        private bool isBlinking = false;
        private Timer blinkTimer;
        private Button lastClickedButton = null;
        private bool isHornPlaying = false; // Track if the horn sound is playing

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_main);

            // Initialize SoundPool
            var attributes = new AudioAttributes.Builder()
                .SetUsage(AudioUsageKind.Media)
                .SetContentType(AudioContentType.Music)
                .Build();

            soundPool = new SoundPool.Builder()
                .SetAudioAttributes(attributes)
                .Build();

            // Load sound files
            soundIds = new Dictionary<int, int>();
            soundIds[Resource.Id.Wail] = soundPool.Load(this, Resource.Raw.Wail, 1);
            soundIds[Resource.Id.Yelp] = soundPool.Load(this, Resource.Raw.Yelp, 1);
            soundIds[Resource.Id.Tone3] = soundPool.Load(this, Resource.Raw.Tone3, 1);
            soundIds[Resource.Id.Ambuwarning] = soundPool.Load(this, Resource.Raw.AmbulanceWarning, 1);
            soundIds[Resource.Id.OtoGlida] = soundPool.Load(this, Resource.Raw.OtoGlidaMDA, 1);
            airhornSoundId = soundPool.Load(this, Resource.Raw.AIRHORN, 1);

            wailButton = FindViewById<Button>(Resource.Id.Wail);
            yelpButton = FindViewById<Button>(Resource.Id.Yelp);
            tone3Button = FindViewById<Button>(Resource.Id.Tone3);
            ambuWarnButton = FindViewById<Button>(Resource.Id.Ambuwarning);
            otoGlidaButton = FindViewById<Button>(Resource.Id.OtoGlida);
            stopButton = FindViewById<Button>(Resource.Id.Stop);
            flashlightButton = FindViewById<Button>(Resource.Id.elsButton);
            airhornButton = FindViewById<Button>(Resource.Id.horn);

            wailButton.Click += (sender, e) => ToggleButtonState(wailButton, soundIds[Resource.Id.Wail]);
            yelpButton.Click += (sender, e) => ToggleButtonState(yelpButton, soundIds[Resource.Id.Yelp]);
            tone3Button.Click += (sender, e) => ToggleButtonState(tone3Button, soundIds[Resource.Id.Tone3]);
            ambuWarnButton.Click += (sender, e) => ToggleButtonState(ambuWarnButton, soundIds[Resource.Id.Ambuwarning]);
            otoGlidaButton.Click += (sender, e) => ToggleButtonState(otoGlidaButton, soundIds[Resource.Id.OtoGlida]);

            // Add flashlight functionality to the Flashlight button click event
            flashlightButton.Click += (sender, e) => { ToggleFlashlight(); ToggleButtonState(flashlightButton, 0); };

            // Add the Stop button click event
            stopButton.Click += (sender, e) => StopSound();

            // Add the Horn button click event to play the horn sound once
            airhornButton.Click += (sender, e) => { ToggleButtonState(airhornButton, airhornSoundId); };
        }

        private void ToggleButtonState(Button button, int soundId)
        {
            if (button == airhornButton)
            {
                // If the Horn button is clicked, play it once
                ToggleHorn();
                return;
            }

            if (lastClickedButton != null && lastClickedButton != button)
            {
                lastClickedButton.SetBackgroundColor(Android.Graphics.Color.ParseColor("#5498ff"));
                StopSound(); // Stop the sound associated with the previous button
            }

            if (lastClickedButton == button)
            {
                lastClickedButton = null;
                button.SetBackgroundColor(Android.Graphics.Color.ParseColor("#5498ff"));
                StopSound(); // Stop the sound associated with this button
            }
            else
            {
                lastClickedButton = button;
                button.SetBackgroundColor(Android.Graphics.Color.ParseColor("#f24b64"));
                PlaySound(soundId);
            }
        }

        private void PlaySound(int soundId)
        {
            soundPool.Play(soundId, 1.0f, 1.0f, 1, -1, 1.0f); // Play the sound once (loop parameter is -1)
        }
        
        private void PlayAirHornSound(int soundId)
        {
            soundPool.Play(soundId, 1.0f, 1.0f, 1, 0, 1.0f); // Play the sound once (loop parameter is 0)
        }

        private void StopSound()
        {
            if (lastClickedButton != null)
            {
                lastClickedButton.SetBackgroundColor(Android.Graphics.Color.ParseColor("#5498ff"));
                lastClickedButton = null;
            }
            soundPool.AutoPause();
        }

        private void ToggleFlashlight()
        {
            try
            {
                if (cameraManager == null)
                {
                    cameraManager = (CameraManager)GetSystemService(CameraService);
                    cameraId = cameraManager.GetCameraIdList()[0];
                }

                if (!isBlinking)
                {
                    isBlinking = true;
                    blinkTimer = new Timer(ToggleFlashlightState, null, 0, 500); // Blink every 500 milliseconds
                }
                else
                {
                    // Stop blinking
                    isBlinking = false;
                    blinkTimer.Dispose();
                    cameraManager.SetTorchMode(cameraId, false);
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions
            }
        }

        private void ToggleFlashlightState(object state)
        {
            isFlashOn = !isFlashOn;
            cameraManager.SetTorchMode(cameraId, isFlashOn);
        }

        private void ToggleHorn()
        {
            PlayAirHornSound(airhornSoundId);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            soundPool.Release();
            if (isBlinking)
            {
                isBlinking = false;
                blinkTimer.Dispose();
            }
        }
    }
}
