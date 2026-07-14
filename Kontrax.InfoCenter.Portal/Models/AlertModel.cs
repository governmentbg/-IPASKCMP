namespace Kontrax.InfoCenter.Portal.Models
{
    public class AlertModel
    {
        private readonly string _alertStyle;
        private readonly string _message;
        private readonly bool _isDismissable;

        public AlertModel(string alertStyle, string message, bool isDismissable)
        {
            _alertStyle = alertStyle;
            _message = message;
            _isDismissable = isDismissable;
        }

        public string AlertStyle
        {
            get { return _alertStyle; }
        }

        public string Message
        {
            get { return _message; }
        }

        public bool IsDismissable
        {
            get { return _isDismissable;  }
        }
    }
}
