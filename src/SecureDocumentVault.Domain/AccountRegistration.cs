namespace SecureDocumentVault.Domain;

public sealed class AccountRegistration
{
    private readonly IAccountRepository _accounts;
    private readonly PasswordHasher _hasher;
    public AccountRegistration(IAccountRepository accounts, PasswordHasher hasher)
    {
        _accounts = accounts;
        _hasher = hasher;
    }

    public async Task<Account> RegisterAsync(
        Email email,
        Password password,
        CancellationToken cancellationToken = default)
    {
        if (await _accounts.ExistsByEmailAsync(email, cancellationToken))
        {
            throw new EmailAlreadyRegisteredException(email);
        }
        var account = Account.Register(email, password, _hasher);
        await _accounts.AddAsync(account, cancellationToken);
        return account;
    }
}