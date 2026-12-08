using P02_SalesDatabase.Data;

using (SalesContext context = new SalesContext())
{
    SeedData.Initialize(context);
}
