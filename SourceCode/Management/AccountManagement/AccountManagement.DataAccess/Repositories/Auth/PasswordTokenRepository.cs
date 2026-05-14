using AccountManagement.DataAccess.DataLayer;
using AccountManagement.DataAccess.Utilities.Security;
using AccountManagement.Domains.Auth;
using Common.Core.Repositories;

namespace AccountManagement.DataAccess.Repositories.Auth
{
    public interface IPasswordTokenRepository : IBaseRepository<PasswordToken, AccountManagementContext>
    {
        #region "Authentication methods"
        PasswordToken AddAndUpdatePasswordToken(PasswordToken passwordToken);
        Task<PasswordToken?> GetPasswordTokenByToken(string token);
        #endregion
    }
    public class PasswordTokenRepository : BaseRepository<PasswordToken, AccountManagementContext>, IPasswordTokenRepository
    {
        public PasswordTokenRepository(AccountManagementContext context) : base(context)
        {
        }

        public PasswordToken AddAndUpdatePasswordToken(PasswordToken passwordToken)
        {
            // Generate access token
            var newToken = TokenGenerator.GenerateRefreshToken();

            // Write token
            var passwordTokenExisting = this.context.PasswordTokens.Where(x => x.AccountInfoId == passwordToken.AccountInfoId).FirstOrDefault();
            if (passwordTokenExisting == null)
            {
                var newPasswordToken = new PasswordToken()
                {
                    Active = true,
                    Archive = false,
                    CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified),
                    UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified),
                    AccountInfoId = passwordToken.AccountInfoId,
                    Token = newToken,
                    ExpiredTime = DateTime.Now.AddHours(2),
                };
                this.context.PasswordTokens.Add(newPasswordToken);
                this.context.SaveChanges();

                return newPasswordToken;
            }
            else
            {
                passwordTokenExisting.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                passwordTokenExisting.Token = newToken;
                passwordTokenExisting.ExpiredTime = DateTime.Now.AddHours(2);
                this.context.PasswordTokens.Update(passwordTokenExisting);
                this.context.SaveChanges();

                return passwordTokenExisting;
            }
        }

        public async Task<PasswordToken?> GetPasswordTokenByToken(string token)
        {
            var passwordTokenExisting = await this.context.PasswordTokens
            .Where(x => x.Token == token && x.Active == true && x.Archive == false)
            .FirstOrDefaultAsync();
            if (passwordTokenExisting == null)
            {
                var passwordToken = new PasswordToken();
                return passwordToken;
            }
            return passwordTokenExisting;
        }
    }
}
