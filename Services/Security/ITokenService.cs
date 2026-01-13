namespace ResignationAPI.Services.Security
{
    public interface ITokenService
    {
        string GenerateToken(int bytes = 32);
    }
}
