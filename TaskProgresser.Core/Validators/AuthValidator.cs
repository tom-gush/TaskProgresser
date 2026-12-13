using System.Text.RegularExpressions;

namespace TaskProgresser.Core.Validators
{
    public static class AuthValidator
    {
        public static readonly int MIN_LOGIN_LENGTH = 3, MAX_LOGIN_LENGTH = 32;
        public static readonly int MIN_PASSWORD_LENGTH = 8, MAX_PASSWORD_LENGTH = 64;

        public static readonly string LOGIN_PATTERN = $"^[a-zA-Z0-9_-]{{{MIN_LOGIN_LENGTH},{MAX_LOGIN_LENGTH}}}$";
        //Пароль: Хотя-бы по одному a-z, A-Z, 0-9 и спецсимволу.
        public static readonly string PASSWORD_PATTERN = $"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[^a-zA-Z0-9\\s])[\\x21-\\x7E]{{{MIN_PASSWORD_LENGTH},{MAX_PASSWORD_LENGTH}}}$";
        
        
        //TODO: Возможно сделать кортеж, который будет возвращать список несоответствий для клиента
        public static bool ValidateLogin(string login) =>
            !string.IsNullOrWhiteSpace(login) && Regex.IsMatch(login, LOGIN_PATTERN);

        public static bool ValidatePassword(string password) =>
            !string.IsNullOrWhiteSpace(password) && Regex.IsMatch(password, PASSWORD_PATTERN);

        public static readonly string LOGIN_ERROR_MESSAGE = $"Логін може містити a-z, A-Z, _, 0-9. Довжина від {MIN_LOGIN_LENGTH} до {MAX_LOGIN_LENGTH} символів.";
        public static readonly string PASSWORD_ERROR_MESSAGE = $"Пароль має містити хоча б один символ із кожного набору: a-z, A-Z, 0-9, спец-символи. Довжина від {MIN_PASSWORD_LENGTH} до {MAX_PASSWORD_LENGTH} символів.";
    }
}
