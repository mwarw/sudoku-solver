using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KillerSudokuSOlver;
internal class GroupBuilder {
	public int sum;
	public List<Cell> cells = new();
	public Group Build() => new Group(cells, sum);

}
