namespace Sfa.Api.Models;

public enum LeadStage
{
  New,
  Contacted,
  Qualified,
  Proposal,
  Won,
  Lost
}

/*Stage	What it means
New	You just got their details
Contacted	You called or emailed them
Qualified	They're interested and could really buy
Proposal	You sent them a price
Won	They bought
Lost	They said no
Why not just use text?

We could have written this in Lead.cs:

c#
public string Stage { get; set; } = "New";

But text accepts anything, so you might end up with "Won", "won" and "Wonn". The computer sees those as three different stages, and your reports would be wrong.

With the enum, you write:

csharp
Stage = LeadStage.Won

If you type LeadStage.Wonn, C# shows an error before the app even runs. VS Code can also suggest the valid choices as you type if you have the C# extension installed.

It's like a dropdown menu compared with an empty text box: a dropdown only lets you pick a real option.

*/