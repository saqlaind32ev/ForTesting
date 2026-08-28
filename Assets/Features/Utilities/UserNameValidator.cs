using Profile;
using TMPro;

namespace Utilities
{
    public static class UsernameValidator
    {
        private static TMP_FontAsset _fontAsset;

        public static void Initialize(TMP_FontAsset fontAsset)
        {
            _fontAsset = fontAsset;
        }

        private static bool IsCharacterAllowed(char character)
        {
            if (!char.IsLetterOrDigit(character))
                return false;

            if (_fontAsset == null)
                return true;

            if (_fontAsset.HasCharacter(character, true))
                return true;

            return false;
        }

        public static bool IsValidUsernameLength(string username)
        {
            if (string.IsNullOrEmpty(username))
                return false;
            
            return username.Length >= ChangeUsernameView.MINIMUM_CHARACTERS;
        }

        public static bool IsValidUsernameCharacters(string username)
        {
            foreach (char c in username)
            {
                if (!IsCharacterAllowed(c))
                    return false;
            }
            return true;
        }

        public static bool IsValidUsername(string username)
        {
            if (string.IsNullOrEmpty(username))
                return false;

            foreach (char c in username)
            {
                if (!IsCharacterAllowed(c))
                    return false;
            }

            return true;
        }

        public static string RemoveInvalidCharacters(string username)
        {
            string result = "";

            foreach (char c in username)
            {
                if (IsCharacterAllowed(c))
                    result += c;
            }

            // Ensure minimum length of username
            if (result.Length >= ChangeUsernameView.MINIMUM_CHARACTERS)
                return result;

            return "UserId7661"; // Default username if invalid
        }
    }
}
