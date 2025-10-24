using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public interface IRoute
{
    Success Traverse(ITrain train);
}
