using EntityFrameworkCore.Data;
using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;

using var context = new FootballLeagueDbContext();
Console.WriteLine(context.DbPath);


//await GetAllTeams();
//await GetOneTeam();
//await GetFilteredTeams();
//await AggregateFuntions();
//GroupByMethod();
//await OrderByMethod();
//await SkipAndTake();
//await CustomData();
//await Notrack();
//await IquerableVsLists();


//await InsertOneRecord();
//await InsertWithLoop();
//await InsertRange();
//await UpdateWithTracking();
//await PrintAllCoaches();
//await UpdateNoTracking();
async Task GetAllTeams()
{
    var teams= await context.Teams.ToListAsync();
    foreach(var t in teams)
    {
        Console.WriteLine(t.Name);
    }
}

async Task GetOneTeam()
{
    //Selecting a single record -First one in the list
    var teamFirst = await context.Coachs.FirstAsync();
    if (teamFirst != null)
    {
        Console.WriteLine(teamFirst.Name);
    }
    var teamFirstOrDefault = await context.Coachs.FirstOrDefaultAsync();
    if (teamFirstOrDefault != null)
    {
        Console.WriteLine(teamFirstOrDefault.Name);
    }

    //Selecting a single record -First one in the list that meets a condition
    var teamFirstWithCondition = await context.Teams.FirstAsync(team => team.Id == 1);
    if (teamFirstWithCondition != null)
    {
        Console.WriteLine(teamFirstWithCondition.Name);
    }
    var teamFirstOrDefaultWithCondition = await context.Teams.FirstOrDefaultAsync(team => team.Id == 1);
    if (teamFirstOrDefaultWithCondition != null)
    {
        Console.WriteLine(teamFirstOrDefaultWithCondition.Name);
    }

    //Selecting a single record -Only one record should be returned, or an exception will be thrown
    var teamSingle = await context.Teams.SingleAsync();
    if (teamSingle != null)
    {
        Console.WriteLine(teamSingle.Name);
    }
    var teamSingleWithCondition = await context.Teams.SingleAsync(team => team.Id == 2);
    if (teamSingleWithCondition != null)
    {
        Console.WriteLine(teamSingleWithCondition.Name);
    }
    var SingleOrDefault = await context.Teams.SingleOrDefaultAsync(team => team.Id == 2);
    if (SingleOrDefault != null)
    {
        Console.WriteLine(SingleOrDefault.Name);
    }

    //Selecting based on Primary Key Id value
    var teamBasedOnId = await context.Teams.FindAsync(3);
    if (teamBasedOnId != null)
    {
        Console.WriteLine(teamBasedOnId.Name);
    }
}

//Applying filters
async Task GetFilteredTeams()
{

    Console.WriteLine("Enter desired team: ");
    var DesiredTeam = Console.ReadLine();
    var teamsFiltered = await context.Teams.Where(t => t.Name == DesiredTeam).ToListAsync();
    foreach (var item in teamsFiltered)
    {
        Console.WriteLine(item.Id);
    }
    Console.WriteLine("Enter pattern : ");
    var pattern = Console.ReadLine();
    var PartialMatches = await context.Teams.Where(t=> t.Name.Contains(pattern)).ToListAsync();
    foreach(var item in PartialMatches)
    {
        Console.WriteLine(item.Id);
    }
    //EF Function

    var PartialMatchTwo = await context.Teams.Where(q=> EF.Functions.Like(q.Name, $"%{pattern}%")).ToListAsync();
    foreach (var item in PartialMatchTwo)
    {
        Console.WriteLine(item.Id);
    }

}

//Aggregate functions
async Task AggregateFuntions()
{
    //Count

    var numOfTeams = await context.Teams.CountAsync();
    Console.WriteLine($"Number of Teams : {numOfTeams}");

    var numOfTeamsSpecificCondition = await context.Teams.CountAsync(q => q.Id == 2);
    Console.WriteLine(numOfTeamsSpecificCondition);

    // Max and Min

    var maxTeams = await context.Teams.MaxAsync(t => t.Id);
    Console.WriteLine(maxTeams);

    var minTeams = await context.Teams.MinAsync(t => t.Id);
    Console.WriteLine(minTeams);

    // Average

    var avgTeams = await context.Teams.AverageAsync(t => t.Id);
    Console.WriteLine(avgTeams);

    //Sum

    var sumTeams = await context.Teams.SumAsync(t => t.Id);
    Console.WriteLine(sumTeams);

}

//Grouping and Aggregating
void GroupByMethod()
{
    var groupedTeams = context.Teams.
    //Where
    GroupBy(q => q.CreatedDate.Date);

    foreach (var group in groupedTeams)
    {
        Console.WriteLine(group.Key);
        Console.WriteLine(group.Sum(q => q.Id));
        foreach (var team in group)
        {
            Console.WriteLine(team.Name);
        }
    }

}

//OrderBy
async Task OrderByMethod()
{
    var OrderedTeams = await context.Teams.
        OrderBy(q => q.Id).
        ToListAsync();
    var OrderedTeamsDescending = await context.Teams.
        OrderByDescending(q => q.Id).
        ToListAsync();
    foreach(var item in OrderedTeams)
    {
        Console.WriteLine(item.Name);
    }
    foreach (var item in OrderedTeamsDescending)
    {
        Console.WriteLine(item.Name);
    }

    //Getting record with highest value
    var maxByDescending = await context.Teams.
        OrderByDescending(q => q.Id).
        FirstOrDefaultAsync();

    //Alternate using MaxBy method
    var maxBy = context.Teams.MaxBy(q => q.Id);


}

async Task insertTeam()
{
    using var context = new FootballLeagueDbContext();
    var teams = new List<Team>
    {
        new Team
        {
            Id = 7,
            Name = "AtleticoMadrid",
            CreatedDate = new DateTime(2024, 3, 3)
        },
        new Team
        {
            Id = 8,
            Name = "Kerala F.C",
            CreatedDate = new DateTime(2024, 6, 6)
        },
        new Team
        {
            Id = 9,
            Name = "BayernMunich",
            CreatedDate = new DateTime(2024, 5, 5)
        }
    };

    await context.Teams.AddRangeAsync(teams);
    await context.SaveChangesAsync();

}

//await insertTeam();

//Skip and Take

async Task SkipAndTake()
{
    var recordCount = 3;
    var pageCount = 0;
    var next = true;
    while (next)
    {
        var teams = await context.Teams.Skip(pageCount * recordCount).
            Take(recordCount).ToListAsync();
        foreach(var team in teams)
        {
            Console.WriteLine(team.Name);
        }
        Console.WriteLine("Enter 'true' for next record and 'false' to quit");
        next=Convert.ToBoolean(Console.ReadLine());
        if(! next) break;
        pageCount++;
    }
}

//Custom Data Selection
async Task CustomData()
{
    var teamNames = await context.Teams.
        Select(q => new { q.Name, q.CreatedDate }).
        ToListAsync();
    foreach (var team in teamNames)
    {
        Console.WriteLine($"{team.Name} - {team.CreatedDate}");
    }


}

//No tracking
async Task Notrack()
{
    var teams = await context.Teams
        .AsNoTracking()
        .ToListAsync();
    foreach(var item  in teams)
    {
        Console.WriteLine(item.Name);
    }
}

//IQueryble Vs Lists

async Task IquerableVsLists()
{
    Console.WriteLine("Enter '1' for team with ID 1 or '2' with 'F.C' in team name");
    var option = Convert.ToInt32(Console.ReadLine());
    List<Team> teamsAsList = new List<Team>();

    teamsAsList = await context.Teams.ToListAsync();
    if (option == 1)
    {
        teamsAsList = teamsAsList.Where(q => q.Id == 1).ToList();
    }
    if (option == 2)
    {
        teamsAsList = teamsAsList.Where(q => q.Name.Contains("F.C")).ToList();
    }
    foreach (var t in teamsAsList)
    {
        Console.WriteLine(t.Name);
    }

    var teamAsQueryble = context.Teams.AsQueryable();
    if (option == 1)
    {
        teamAsQueryble = teamAsQueryble.Where(q => q.Id == 1);
    }
    if (option == 2)
    {
        teamAsQueryble = teamAsQueryble.Where(q => q.Name.Contains("F.C"));
    }

    teamsAsList = teamAsQueryble.ToList();
    foreach (var t in teamsAsList)
    {
        Console.WriteLine(t.Name);
    }
}

//Insertion
async Task InsertOneRecord()
{
    var newCoach = new Coach
    {
        Name = "Jose Mourinho",
        CreatedDate = DateTime.Now,
    };
    await context.Coachs.AddAsync(newCoach);
    await context.SaveChangesAsync();
}

async Task InsertWithLoop()
{
    var newCoach = new Coach
    {
        Name = "Jose Mourinho",
        CreatedDate = DateTime.Now,
    };
    var newCoach1 = new Coach
    {
        Name = "Theodore Whitmore",
        CreatedDate = DateTime.Now,
    };
    List<Coach> coaches = new List<Coach>
    {
        newCoach1,
        newCoach
    };
    foreach (var coach in coaches)
    {
        await context.Coachs.AddAsync(coach);
    }
    await context.SaveChangesAsync();
}

async Task InsertRange()
{
    var newCoach = new Coach
    {
        Name = "Jose Mourinho",
        CreatedDate = DateTime.Now,
    };
    var newCoach1 = new Coach
    {
        Name = "Theodore Whitmore",
        CreatedDate = DateTime.Now,
    };
    List<Coach> coaches = new List<Coach>
    {
        newCoach1,
        newCoach
    };
    await context.Coachs.AddRangeAsync(coaches);
    await context.SaveChangesAsync();
}

//Updation
async Task UpdateWithTracking()
{
    var coach = await context.Coachs.FindAsync(5);
    coach.Name = "Natraj";

    var coach1 = await context.Coachs.FindAsync(2);
    coach1.Name = "Sachin";       

    var coach3 = await context.Coachs.FindAsync(3);
    coach3.Name = "Pardhu";        

    var coach4 = await context.Coachs.FindAsync(4);
    coach4.Name = "Adithya";       

    var coach6 = await context.Coachs.FindAsync(6);
    coach6.Name = "Pep Guardiola"; 

    var coach7 = await context.Coachs.FindAsync(9);
    coach7.Name = "Arboela";       

    var coach8 = await context.Coachs.FindAsync(10);
    coach8.Name = "Anceleoitte";   

    await context.SaveChangesAsync(); 
}

async Task UpdateNoTracking()
{
    // We cannot use find with no tracking enabled, so we look for the FirstOrDefault()
    var coach1 = await context.Coachs
        .AsNoTracking()
        .FirstOrDefaultAsync(q => q.Id == 10);
    coach1.Name = "Testing No Tracking Behavior - Entity State Modified";

    // We can either call the Update() method or change the Entity State manually
    //context.Update(coach1);
    context.Entry(coach1).State = EntityState.Modified;
    await context.SaveChangesAsync();
}

async Task PrintAllCoaches()
{
    var coaches = await context.Coachs.ToListAsync();
    foreach (var coach in coaches)
    {
        Console.WriteLine($"Id: {coach.Id}, Name: {coach.Name}");
    }
}

//Delete opereations
//Delete where id = 1

