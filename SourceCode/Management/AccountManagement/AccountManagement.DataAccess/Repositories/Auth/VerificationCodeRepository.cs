namespace AccountManagement.DataAccess.Repositories.Auth
{
    public interface IVerificationCodeRepository : IBaseRepository<VerificationCode, AccountManagementContext>
    {
        Task<VerificationCode> CreateVerificationCode(long accountInfoId, string email, int expirationMinutes = 5);
        Task<VerificationCode?> GetValidVerificationCode(string email, string code);
        Task MarkCodeAsUsed(long verificationCodeId);
        Task InvalidatePreviousCodes(long accountInfoId);
    }

    public class VerificationCodeRepository : BaseRepository<VerificationCode, AccountManagementContext>, IVerificationCodeRepository
    {
        public VerificationCodeRepository(AccountManagementContext context) : base(context)
        {
        }

        public async Task<VerificationCode> CreateVerificationCode(long accountInfoId, string email, int expirationMinutes = 5)
        {
            // Invalidate previous codes for this account
            await InvalidatePreviousCodes(accountInfoId);

            // Generate 5-digit code
            var random = new Random();
            var code = random.Next(10000, 99999).ToString();

            var verificationCode = new VerificationCode
            {
                AccountInfoId = accountInfoId,
                Email = email,
                Code = code,
                ExpiredTime = DateTime.Now.AddMinutes(expirationMinutes),
                IsUsed = false,
                Active = true,
                Archive = false,
                CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified),
                UpdatedAt = DateTime.Now
            };

            context.VerificationCodes.Add(verificationCode);
            await context.SaveChangesAsync();

            return verificationCode;
        }

        public async Task<VerificationCode?> GetValidVerificationCode(string email, string code)
        {
            return await context.VerificationCodes
                .Where(v => v.Email == email
                    && v.Code == code
                    && v.IsUsed == false
                    && v.ExpiredTime > DateTime.Now
                    && v.Active == true
                    && v.Archive == false)
                .OrderByDescending(v => v.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task MarkCodeAsUsed(long verificationCodeId)
        {
            var code = await context.VerificationCodes
                .FirstOrDefaultAsync(v => v.VerificationCodeId == verificationCodeId);

            if (code != null)
            {
                code.IsUsed = true;
                code.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                context.VerificationCodes.Update(code);
                await context.SaveChangesAsync();
            }
        }

        public async Task InvalidatePreviousCodes(long accountInfoId)
        {
            var previousCodes = await context.VerificationCodes
                .Where(v => v.AccountInfoId == accountInfoId && v.IsUsed == false && v.Active == true)
                .ToListAsync();

            foreach (var code in previousCodes)
            {
                code.IsUsed = true;
                code.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
            }

            if (previousCodes.Count > 0)
            {
                await context.SaveChangesAsync();
            }
        }
    }
}
