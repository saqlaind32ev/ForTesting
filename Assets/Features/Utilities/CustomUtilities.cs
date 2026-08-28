using System;
using System.Globalization;
using DG.Tweening;
using Mindstorm.Store;
using UnityEngine;
using UnityEngine.SceneManagement;

using Screen = UnityEngine.Device.Screen;

namespace Core.Utils
{
    public static class CustomUtilities
    {
        private static Camera _camera;

        private static Camera Camera
        {
            get
            {
                if (_camera == null)
                {
                    _camera= Camera.main;
                }

                return _camera;
            }
        }
        
        private static readonly float DefaultScreenHeight = 2436f;

        public static int GetDeviceIdByAspectRatio()
        {
            float height = Screen.currentResolution.height;
            float width = Screen.currentResolution.width;
            double ratio = height / width;
            ratio = Math.Round(ratio, 2);
            if (ratio is > 1.2 and < 1.5) //Ipad
            {
                return 0;
            }

            if (ratio is > 1.76 and < 1.8) //Iphone8
            {
                return 1;
            }

            if (ratio is > 2.2 and < 2.3) //S22 20:9
            {
                return 3;
            }
            
            if (ratio is > 1.5 and < 1.7)
            {
                return 4;
            }

            return 2; //Iphone X
        }

        public static string TimeFromSeconds(int seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(seconds);
            //here backslash is must to tell that colon is
            //not the part of format, it just a character that we want in output
            if (time.Hours != 0)
            {
                return time.ToString(@"hh\:mm");
            }

            return time.ToString(@"mm\:ss");
        }

        public static Vector2 GetPointOnCircle(Vector3 center, float radius, float angle)
        {
            var pos = new Vector3
            {
                y = center.z + (radius * Mathf.Cos(angle / (180f / Mathf.PI))),
                z = center.y,
                x = center.x + (radius * Mathf.Sin(angle / (180f / Mathf.PI)))
            };

            return pos;

        }
        
        public static string TimeFromSecondsNoLetter(int seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(seconds);

            if (time.Days > 0)
            {
                return $"{time.Days}";
            }

            if (time.Hours > 0)
            {
                return $"{time.Hours}";
            }

            if (time.Minutes > 0)
            {
                return $"{time.Minutes}";
            }

            return $"{time.Seconds}";
        }
        
        public static string TimeFromSecondsSingleLetter(int seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(seconds);

            if (time.Days > 0)
            {
                return $"{time.Days}D";
            }

            if (time.Hours > 0)
            {
                return $"{time.Hours}H";
            }

            if (time.Minutes > 0)
            {
                return $"{time.Minutes}M";
            }

            return $"{time.Seconds}S";
        }

        public static string TimeFromSecondsDoubleLetter(int seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(seconds);

            if (time.Days > 0)
            {
                return $"{time.Days}D {time.Hours}H";
            }

            if (time.Hours > 0)
            {
                return $"{time.Hours}H {time.Minutes}M";
            }

            if (time.Minutes > 0)
            {
                return $"{time.Minutes}M {time.Seconds}S";
            }

            return $"{time.Seconds}S";
        }

        public static string TimeFromSecondsWithOutFinalCounter(int seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(seconds);

            if (time.Days > 0)
            {
                return $"{time.Days}d {time.Hours}h";
            }

            if (time.Hours > 0)
            {
                return $"{time.Hours}h {time.Minutes}m";
            }

            if (time.Minutes > 0)
            {
                return $"{time.Minutes}m {time.Seconds}s";
            }

            return $"{1}m";
        }
        
        public static string TimeFromSecondsSingleFullWord(int seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(seconds);

            if (time.Days > 0)
            {
                var daysText = time.Days == 1 ? "Day" : "Days";
                return $"{time.Days} {daysText}";
            }

            if (time.Hours > 0)
            {
                var hoursText = time.Hours == 1 ? "Hour" : "Hours";
                return $"{time.Hours} {hoursText}";
            }

            if (time.Minutes > 0)
            {
                var minutesText = time.Minutes == 1 ? "Minute" : "Minutes";
                return $"{time.Minutes} {minutesText}";
            }

            var secondOnlyText = time.Seconds == 1 ? "Second" : "Seconds";
            return $"{time.Seconds} {secondOnlyText}";
        }

        
        public static float GetOffScreenOffset()
        {
            return (DefaultScreenHeight / (float) Screen.height) * Screen.width;
        }

        public static Vector3 GetWorldToScreenPosition(Vector3 pos)
        {
            
            var viewportPoint = Camera.WorldToViewportPoint(pos);
            Vector2 destination=new Vector2(
                ((viewportPoint.x*Screen.width)-(Screen.width*0.5f)),
                ((viewportPoint.y*Screen.height)-(Screen.height*0.5f)));

            return destination;
            //return Camera.WorldToScreenPoint(pos);
            
        }

        public static Vector3 GetScreenToWorldPosition(Vector3 position)
        {
            return Camera.ScreenToWorldPoint(position);
        }

        public static float GetCameraSize() => Camera.orthographicSize;
        
        public static bool IsHexaEditorScene() => SceneManager.GetActiveScene().name == "EditorScene";
        
        
        public static float GetDecayValueForIndex(int index,float defaultValue,float decay)
        {
            return GetDelayVariance(index,defaultValue,decay) - defaultValue;
        }

        private static float GetDelayVariance(int id,float defaultValue,float decay)
        {
            float value = defaultValue;
            if (id >0)
            {
                value = GetDelayVariance(id - 1,defaultValue,decay) + GetDecayPercentage(id,defaultValue,decay);
            }

            return value;
        }
        
        private static float GetDecayPercentage(int id,float defaultValue,float decay)
        {
            float value = defaultValue;
            while (id >0)
            {
                value *= decay;
                id--;
            }

            return value;
        }
        
        
        public static string ShortScore(int score)
        {
            double newScore = score;
            int digitsCount = 0;
            while (score > 0)
            {
                score /= 10;
                digitsCount++;
            }
        
            if (digitsCount >= 7)
            {
                newScore /= 1000000;
                newScore = Math.Round(newScore, 2);
                return $"{newScore}M";
            }

            if (digitsCount > 4)
            {
                newScore /= 1000;
                newScore = Math.Round(newScore, 1);
                return $"{newScore}K";
            }
        
        

            return $"{newScore}";
        }

        public static string GetFullCountryNameFromCode(string countryCode)
        {
            if (!string.IsNullOrEmpty(countryCode))
            {
                try
                {
                    var regionInfo = new System.Globalization.RegionInfo(countryCode);
                    return regionInfo.EnglishName;
                }
                catch (Exception)
                {
                    // ignored
                }
            }

            return countryCode;
        }
        
        internal static string GetTimeFromAmount(IAPReward reward)
        {
            return $"x{reward.RewardAmount}";
        }

        public static string FormatNumberWithSpaces(int number)
        {
            return number.ToString("N0", new CultureInfo("en-US"));
        }
        
        public static Tweener DOPropertyBlockColor(Renderer renderer, string propertyName, Color targetValue, float duration)
        {
            MaterialPropertyBlock mpb = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(mpb);

            Color startValue = mpb.GetVector(propertyName);
        
            
            if (startValue == Color.clear && !mpb.isEmpty) 
            {
                if(renderer.sharedMaterial != null && renderer.sharedMaterial.HasProperty(propertyName))
                    startValue = renderer.sharedMaterial.GetColor(propertyName);
            }

            // 3. Tween using DOTween.To
            return DOTween.To(
                () => startValue,
                (x) => {
                    renderer.GetPropertyBlock(mpb);
                    mpb.SetColor(propertyName, x);
                    renderer.SetPropertyBlock(mpb);
                },
                targetValue,
                duration
            ).SetTarget(renderer);
        }
    }
}