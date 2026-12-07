using GYMSystem_Part04.Entites.Enums;

namespace GYMSystem_Part04.Entites
{
    public class Trainer : GymUser
    {
        public Specailities Specailty { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
