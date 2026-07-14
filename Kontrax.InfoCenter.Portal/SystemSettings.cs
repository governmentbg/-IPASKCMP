using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Kontrax.InfoCenter.DAL;
using System.Threading;

namespace Kontrax.InfoCenter.Portal
{
    public static class SystemSettings
    {
        private static SETTING _Settings;
        private static string _GoogleMapsURL = "https://maps.googleapis.com/maps/api/js?libraries=visualization&language=";
        public static string GoogleMapsURL { 
            get{
                var locale = Thread.CurrentThread.CurrentCulture.Name.Substring(0,2);
                return _GoogleMapsURL + locale;
            } 
        }
        public static SETTING Settings
        {
            get
            {
                return _Settings;
            }
            set
            {
                _Settings = value;
                Update();
            }
        }

        private static void Update()
        {
            if (_Settings.GOOGLE_MAPS_KEY != null && _Settings.GOOGLE_MAPS_KEY.Length > 0)
            {
                // Стара версия с поддръжка на IE
                // _GoogleMapsURL = "https://maps.googleapis.com/maps/api/js?v=3.47&key=" + _Settings.GOOGLE_MAPS_KEY + "&language=";
                _GoogleMapsURL = "https://maps.googleapis.com/maps/api/js?key=" + _Settings.GOOGLE_MAPS_KEY + "&libraries=visualization&language=";
            }
        }

    }
}