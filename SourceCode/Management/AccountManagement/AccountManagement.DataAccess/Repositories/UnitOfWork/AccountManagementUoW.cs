//-----------------------------------------------------------------------
// <copyright file="AccountManagementUoW.cs" company="Vietnam Informatics Technology Solution Joint Stock Company">
//     Namespace : AccountManagement.DataAccess.Repositories.UnitOfWork
//     Class     : AccountManagementUoW
//     Author    : Duong Nam
//     Date      : 12/03/2026 14:33:47
//     Copyright (c) Vietnam Informatics Technology Solution Joint Stock Company. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using AccountManagement.DataAccess.DataLayer;
using AccountManagement.DataAccess.Repositories.Auth;

namespace AccountManagement.DataAccess.Repositories.UnitOfWork
{
    public interface IAccountManagementUoW
    {
        #region "Commit/Rollback"
        void Commit();

        Task CommitAsync();

        void Rollback();

        Task RollbackAsync();
        #endregion

        #region "Auth repository"
        IAuthenticationRepository AuthenticationRepository { get; }

        IPasswordTokenRepository PasswordTokenRepository { get; }

        IVerificationCodeRepository VerificationCodeRepository { get; }
        #endregion

        #region "Privilege repository"
        IPrivilegeRepository PrivilegeRepository { get; }
        #endregion

        #region "AccountGroup Repository"
        IAccountGroupRepository AccountGroupRepository { get; }
        #endregion

        #region "Account Repository"
        IAccountRepository AccountRepository { get; }
        #endregion
    }

    public class AccountManagementUoW : IAccountManagementUoW
    {
        #region "Constructor"
        private readonly AccountManagementContext Context;

        public AccountManagementUoW(AccountManagementContext Context) => (this.Context) = Context;
        #endregion

        #region "Commit/Rollback"
        public void Commit() { this.Context.SaveChanges(); }

        public async Task CommitAsync() { await this.Context.SaveChangesAsync(); }

        public async Task RollbackAsync() { await this.Context.DisposeAsync(); }

        public void Rollback() { this.Context.Dispose(); }
        #endregion

        #region "Auth repository"
        private AuthenticationRepository? authenticationRepository;
        private PasswordTokenRepository? passwordTokenRepository;


        public IAuthenticationRepository AuthenticationRepository
        {
            get
            {
                return authenticationRepository =
                    authenticationRepository ?? new AuthenticationRepository(this.Context, this.privilegeRepository);
            }
        }

        public IPasswordTokenRepository PasswordTokenRepository
        {
            get
            {
                return passwordTokenRepository = passwordTokenRepository ?? new PasswordTokenRepository(this.Context);
            }
        }

        private VerificationCodeRepository? verificationCodeRepository;

        public IVerificationCodeRepository VerificationCodeRepository
        {
            get
            {
                return verificationCodeRepository =
                    verificationCodeRepository ?? new VerificationCodeRepository(this.Context);
            }
        }
        #endregion

        #region "Privilege repository"
        private PrivilegeRepository? privilegeRepository;

        public IPrivilegeRepository PrivilegeRepository
        {
            get { return privilegeRepository = privilegeRepository ?? new PrivilegeRepository(this.Context); }
        }
        #endregion

        #region "AccountGroup Repository"
        private AccountGroupRepository? accountGroupRepository;

        public IAccountGroupRepository AccountGroupRepository
        {
            get { return accountGroupRepository = accountGroupRepository ?? new AccountGroupRepository(this.Context); }
        }
        #endregion

        #region "Account Repository"
        private AccountRepository? accountRepository;

        public IAccountRepository AccountRepository
        {
            get { return accountRepository = accountRepository ?? new AccountRepository(this.Context); }
        }
        #endregion
    }
}
