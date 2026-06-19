using NuptialNet.Models;

namespace NuptialNet.Data;

public static class DbSeeder
{
    public static void Seed(ApplicationDbContext db)
    {
        if (db.Ceremonies.Any())
            return; // don't reseed if data exists

        db.Ceremonies.AddRange(
            new Ceremony
            {
                ApplicantOneName = "Jack Smith",
                ApplicantTwoName = "Mary Rogers",
                CeremonyDateTime = DateTime.Now.AddDays(3),
                CeremonyType = "Online Zoom",
                Country = "USA",
                TimeZone = "MST",
                IsOnline = true,
                ZoomLink = "https://zoom.us/example1",
                Status = "Scheduled",
                Notes = "Evening ceremony"
            },
            new Ceremony
            {
                ApplicantOneName = "David Kim",
                ApplicantTwoName = "Alex Rivera",
                CeremonyDateTime = DateTime.Now.AddDays(7),
                CeremonyType = "In Person",
                Country = "Ukraine",
                TimeZone = "EET",
                IsOnline = false,
                Status = "Scheduled",
                Notes = "Destination ceremony"
            },
            new Ceremony
            {
                ApplicantOneName = "Sarah Johnson",
                ApplicantTwoName = "Emily Davis",
                CeremonyDateTime = DateTime.Now.AddDays(10),
                CeremonyType = "Online Zoom",
                Country = "Israel",
                TimeZone = "IST",
                IsOnline = true,
                ZoomLink = "https://zoom.us/example2",
                Status = "Scheduled",
                Notes = "Morning ceremony"
            }
        );

        db.SaveChanges();
    }
}