var p=In.ReadToEnd();
Print(p.Aggregate(0,(n,c)=>n+("oygbvr".IndexOf(c)+6-(n%6))%6+1));
Print(p.OrderByDescending("oygbvr".IndexOf).Aggregate(0,(n,c)=>n+("oygbvr".IndexOf(c)+6-(n%6))%6+1));