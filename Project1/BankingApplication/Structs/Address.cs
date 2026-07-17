//Struct example

//Storing address as struct as it can be a small value type
namespace BankingApplication.Structs
{
    internal struct Address
    {
        public string HouseNumber { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string Pincode { get; set; }

        //Overriding ToString method to display address details
        public override string ToString()
        {
            string housnumber = HouseNumber ?? string.Empty;
            string street = Street ?? string.Empty;
            return $"{housnumber}, {street}, {City}, {State}, {Country} - {Pincode}";
        }
    }
}