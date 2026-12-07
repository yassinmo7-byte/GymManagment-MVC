using MVC_GYM_WEB.Enums;

namespace MVC_GYM_WEB.Entities
{
    public class Trainer: GymUser
    {

        public DateTime HireDate {  get; set; }

        public Specialities Specialities { get; set; }



        public ICollection<Session> TrainerSessions { get; set; }= new HashSet<Session>();

    }
}
