namespace MVC_GYM_WEB.Entities
{
    public class Session : BaseEntity
    {

        public int Capicity {  get; set; }

        public string Description { get; set; } = default!;

        public DateTime StartDate {  get; set; }

        public DateTime EndDate { get; set; }





        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; }

        
          
    }
}
