using Domain.Enums;

namespace Application.UseCases.Sessions.Commands
{
    public class CreateSessionCommand
    {
        public SessionEnums.Result Result { get; set; }
        public string Observations { get; set; } = string.Empty;
        public SessionEnums.GeneralEvolution GeneralEvolution { get; set; }
        public string Token { get; set; } = string.Empty;
        public List<AttachedFileCommand> AttachedFiles { get; set; } = new();
    }
}
