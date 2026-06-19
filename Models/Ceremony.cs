using System.ComponentModel.DataAnnotations;

namespace NuptialNet.Models;

public class Ceremony
{
    public int Id { get; set; }

    [Required]
    public string ApplicantOneName { get; set; } = "";

    [Required]
    public string ApplicantTwoName { get; set; } = "";

    [Required]
    public DateTime CeremonyDateTime { get; set; }

    public string CeremonyType { get; set; } = "";

    public string Country { get; set; } = "";

    public string TimeZone { get; set; } = "";

    public bool IsOnline { get; set; }

    public string ZoomLink { get; set; } = "";

    public string Notes { get; set; } = "";

    public string Status { get; set; } = "Scheduled";
}