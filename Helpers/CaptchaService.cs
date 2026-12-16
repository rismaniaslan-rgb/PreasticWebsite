using Microsoft.AspNetCore.Http;

namespace PreasticWeb.Helpers
{
    public class CaptchaChallenge
    {
        public string Question { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
    }

    public class CaptchaService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string SessionPrefix = "CAPTCHA_";

        public CaptchaService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // ============================================
        // Generate a new challenge (question + answer in session)
        // ============================================
        public CaptchaChallenge Generate()
        {
            var rng = Random.Shared;
            int a, b, op, answer;
            string question;

            op = rng.Next(0, 3); // 0 = +, 1 = -, 2 = ×

            switch (op)
            {
                case 0: // addition
                    a = rng.Next(2, 10);
                    b = rng.Next(2, 10);
                    question = $"{a} + {b} = ?";
                    answer = a + b;
                    break;

                case 1: // subtraction (always positive)
                    a = rng.Next(3, 12);
                    b = rng.Next(1, a);
                    question = $"{a} − {b} = ?";
                    answer = a - b;
                    break;

                default: // multiplication (small numbers)
                    a = rng.Next(2, 7);
                    b = rng.Next(2, 7);
                    question = $"{a} × {b} = ?";
                    answer = a * b;
                    break;
            }

            string id = Guid.NewGuid().ToString("N");

            var session = _httpContextAccessor.HttpContext?.Session;
            session?.SetString(SessionPrefix + id, answer.ToString());

            return new CaptchaChallenge
            {
                Question = question,
                Id = id
            };
        }

        // ============================================
        // Validate the user's answer (single-use)
        // ============================================
        public bool Validate(string? id, string? userAnswer)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(userAnswer))
                return false;

            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return false;

            string key = SessionPrefix + id;
            string? stored = session.GetString(key);

            // Single-use — remove right away
            session.Remove(key);

            if (string.IsNullOrEmpty(stored)) return false;

            if (!int.TryParse(userAnswer.Trim(), out int userVal)) return false;
            if (!int.TryParse(stored, out int correct)) return false;

            return userVal == correct;
        }
    }
}