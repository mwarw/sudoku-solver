namespace KillerSudokuSOlver
{
    internal class Program
    {
		const int basicSum = 9+8+7+6+5+4+3+2+1;
		static StreamWriter  file;

		static string cached = "";
		static void FlushCache(){
			Console.Write(cached);
			file.Write(cached);
			cached = "";
		}

        static void Main(string[] args)
        {
			Cell[,] board = new Cell[9,9];

			for(int i = 0; i < 9; i++){
				for(int j = 0; j < 9; j++){
					board[i,j] = new Cell();				
				}			
			}

			bool killer = true;
			string groupDefFilename = "e.grdf";
			string groupingFilename = "e.grp";
			string boardFilename = "clr.brd";
			string folderDir = "C:\\Users\\Maja\\Desktop\\Sudoku\\";
			string logFolder = "logs\\";

			
			file = new StreamWriter(File.Create(folderDir+logFolder+System.DateTime.Now.ToString("dd_MM_yyyy_HHmmss")+".log"));

			string[] groupLines = File.ReadAllLines(folderDir+groupDefFilename);
			Dictionary<char, GroupBuilder> groupBuilders = new Dictionary<char, GroupBuilder>(groupLines.Length);

			if(killer){
				foreach (string line in groupLines) {
					string[] split = line.Split(' ');
					char key = split[0][0];
					int sum = int.Parse(split[1]);
					GroupBuilder newBuilder = new GroupBuilder();
					newBuilder.sum = sum;
					groupBuilders.Add(key, newBuilder);
				}
			}

			int y = 0;
			foreach (string line in File.ReadAllLines(folderDir+boardFilename)){
				int x = 0;
				foreach(char c in line){
					if(c != '.'){
						board[x,y].SetNumber(c-'0');
					}
					x++;
				}
				y++;
			}

			if(killer){
				y = 0;
				foreach (string rawLine in File.ReadAllLines(folderDir+groupingFilename)){
					int x = 0;
					string line = rawLine.Replace(" ", "");
					foreach(char c in line){
						groupBuilders[c].cells.Add(board[x,y]);
						x++;
					}
					y++;
				}
			}

			List<Group> groups = new List<Group>(groupBuilders.Count + 3*9);
			foreach(KeyValuePair<char, GroupBuilder> pair in groupBuilders){
				groups.Add(pair.Value.Build());
				Console.Write(pair.Key);
			}

			for (int i = 0;i<9;i++){
				List<Cell> row = new List<Cell>(9);
				List<Cell> column = new List<Cell>(9);
				List<Cell> block = new List<Cell>(9);

				for(int j = 0; j<9; j++){
					row.Add(board[j,i]);
					column.Add(board[i,j]);
					block.Add(board[(i%3)*3 + (j%3), 3*(i/3) + j/3]);
				}
				
				groups.Add(new Group(column, basicSum));
				Console.Write("|");

				groups.Add(new Group(row, basicSum));
				Console.Write("-");

				groups.Add(new Group(block, basicSum));
				Console.Write(i+1);

			}

			for(int i = 0;i<groups.Count;i++){
				for(int j = i+1;j<groups.Count;j++){
					if(groups[i].size > groups[j].size){
						Group temp = groups[i];
						groups[i] = groups[j];
						groups[j] = temp;					
					}				
				}
			}
			Console.WriteLine("");
			y = 0;
			for(int i = 0; !IsSolved(board); i = (i+1)%groups.Count){
				groups[i].UpdateFromCells();
				groups[i].UpdateCells();
				y++;				
				PrintBoard(board,groups[i]);
				cached += ($"({i+1}/{groups.Count}) [{y/groups.Count}]\n");
				FlushCache();
			}
			PrintBoard(board, null);
			FlushCache();

        }
		private static bool IsSolved(Cell[,] board){
			foreach(Cell cell in board){
				if(cell.CountPosibilities() > 1) return false;
			}		
			return true;		
		}

		private static void PrintBoard(Cell[,] board, Group currentGroup){
			cached +=("================================================\n");
			if(currentGroup != null) cached += $"({currentGroup.comboCount})\n";
			for(int y = 0; y < 9; y++){
				string possibilityLine = "";
				string solutionLine = "";
				string groupIndicator = "";

				for(int x = 0; x < 9; x++){
					if(x%3 == 0){
						possibilityLine +=" ";
						solutionLine += " ";
						groupIndicator += " ";
					}
					if(currentGroup != null){
						groupIndicator += currentGroup.Contains(board[x,y])? "O":".";
					
					}

					int possCount = board[x,y].CountPosibilities();
					if(possCount == 1){
						possibilityLine += ".";
						solutionLine += board[x,y].GetNumber();
					}else if(possCount == 0){
						possibilityLine += "=";
						solutionLine += "X";
					}else{
						possibilityLine += possCount;
						solutionLine += ".";				
					}				
				}
				
				cached += (possibilityLine + "              " +solutionLine+ "              " +groupIndicator+"\n");
				if(y%3 == 2){
					cached +=("\n");
				}	
				
			
			}		
		}		
    }

	
}
