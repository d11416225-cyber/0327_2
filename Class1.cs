using System;

public class Manager
{
	public readonly DateTime Staraup;

	public Manager()
	{
		Startup = DateTime.Now;
	}

	public DateTime GetStartup ()
	{
		return Startup();
	}
}
