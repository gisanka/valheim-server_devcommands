using System;
using System.Collections.Generic;
using Xunit;

namespace ServerDevcommands.Tests;

public class MultiCommandsTests
{
  [Fact]
  public void InvalidWaitsReportErrorsAndContinueAfterDelay()
  {
    var errors = new List<Exception>();
    try
    {
      var nonFiniteWait = $"wait {float.NaN}";
      MultiCommands.Handle(null!, ["wait invalid", "wait 1000", nonFiniteWait], errors.Add);
      MultiCommands.Execute(0.1f);
      Assert.Single(errors);
      Assert.Contains("wait invalid", errors[0].Message);
      MultiCommands.Execute(0.5f);
      Assert.Single(errors);
      MultiCommands.Execute(0.6f);
      Assert.Equal(2, errors.Count);
      Assert.Contains(nonFiniteWait, errors[1].Message);
      Assert.Equal("Wait duration must be finite.", errors[1].InnerException?.Message);
    }
    finally
    {
      MultiCommands.ClearGroups();
    }
  }
}
