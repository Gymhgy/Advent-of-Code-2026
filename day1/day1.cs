var x=In.ReadToEnd().Split('\n').Select(int.Parse).ToList();
Print(x.GroupBy(x=>x).OrderByDescending(x=>x.Count()).Take(3).Aggregate(1,(p,c)=>p*c.Key));
Print(x.GroupBy(x=>x).OrderBy(x=>x.Count()).Take(3).Aggregate(1,(p,c)=>p*c.Key));