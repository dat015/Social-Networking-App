using server.DTO;

namespace Message_app.Interfaces
{
    public interface ISettingSV
    {
        Task ChangeEmailSetting(ChangeEmailDTO emailDTO);
        Task<ChangePasswordDTO> ChangePassSetting(ChangePasswordDTO changePasswordDTO);
        public Task VerifyOtp(VerifyOtpDTO dto);
    }
}