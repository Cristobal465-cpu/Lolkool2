using System;
using UnityEngine;

namespace Nocturne
{
    public static class MobileTextInput
    {
        private static TouchScreenKeyboard _keyboard;
        private static string _activeId;
        private static bool? _isMobileCached;

        public static bool IsMobile
        {
            get
            {
                if (_isMobileCached.HasValue)
                    return _isMobileCached.Value;

                bool mobile = false;
                try
                {
                    mobile = Application.platform == RuntimePlatform.Android
                          || Application.platform == RuntimePlatform.IPhonePlayer;
                }
                catch
                {
                    mobile = true;
                }

                _isMobileCached = mobile;
                return mobile;
            }
        }

        public static bool IsActiveFor(string id)
        {
            return _keyboard != null && _activeId == id;
        }

        public static void Open(string id, string initialText, int maxLength = 128, bool multiline = false, bool secure = false)
        {
            if (!IsMobile)
                return;

            Close();

            string safeText = initialText ?? string.Empty;
            if (maxLength > 0 && safeText.Length > maxLength)
                safeText = safeText.Substring(0, maxLength);

            try
            {
                _keyboard = TouchScreenKeyboard.Open(
                    safeText,
                    TouchScreenKeyboardType.Default,
                    false,      // autocorrection
                    multiline,
                    secure
                );
                _activeId = id;
            }
            catch (Exception ex)
            {
                _keyboard = null;
                _activeId = null;
                Debug.LogWarning($"[MobileTextInput] No se pudo abrir TouchScreenKeyboard: {ex.Message}");
            }
        }

        public static bool Poll(string id, ref string value, out bool submitted, int maxLength = 128)
        {
            submitted = false;
            if (!IsActiveFor(id))
                return false;

            bool changed = false;

            try
            {
                string typed = (_keyboard.text ?? string.Empty).Normalize(System.Text.NormalizationForm.FormC);
                if (maxLength > 0 && typed.Length > maxLength)
                    typed = typed.Substring(0, maxLength);

                if (typed != value)
                {
                    value = typed;
                    changed = true;
                }

                TouchScreenKeyboard.Status status = _keyboard.status;
                if (status != TouchScreenKeyboard.Status.Visible)
                {
                    submitted = status == TouchScreenKeyboard.Status.Done;
                    Close();
                }
            }
            catch
            {
                Close();
            }

            return changed;
        }

        public static void Close()
        {
            if (_keyboard != null)
            {
                try
                {
                    _keyboard.active = false;
                }
                catch { }
            }

            _keyboard = null;
            _activeId = null;
        }
    }
}
