using StudentSystem.Data;
using StudentSystem.Data;

using (StudentSystemContext context = new StudentSystemContext())
{
    SeedData.Initialize(context);
}
