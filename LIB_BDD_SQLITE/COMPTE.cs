namespace LIB_BDD_SQLITE
{
    public class COMPTE
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Salt { get; set; }
        //...................

        public int Role { get; set; }
        //---------------------------------

        public COMPTE_DTO To_Dto()
        {
            return new COMPTE_DTO() { Id = Guid.Parse(this.Id), Username = this.Username, Role = this.Role };
        }
    }
}
