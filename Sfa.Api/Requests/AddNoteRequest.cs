using System.ComponentModel.DataAnnotations;

namespace Sfa.Api.Requests;

public class AddNoteRequest
{
  [Required, StringLength(1000)]
  public string Text { get; set; } = "";
}