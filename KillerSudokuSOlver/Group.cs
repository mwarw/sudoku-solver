using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KillerSudokuSOlver;
internal class Group {
	public int size => cells.Count;
	public int comboCount => combinations.Count;

	private int sum;
	private List<Cell> cells;
	private List<int[]> combinations;

	public void UpdateFromCells(){
		combinations.RemoveAll((int[] c) => !CheckCombo(c));
	}

	public bool Contains(Cell cell){
		return cells.Contains(cell);
	}

	public void UpdateCells(){
		for(int i = 0; i< cells.Count; i++){
			int mask = 0;
			foreach(int[] combo in combinations){
				mask = mask | (1 << (combo[i]-1));				
			}	
			cells[i].ApplyMask(mask);
		}
	}

	public Group(List<Cell> cells, int sum){
		this.cells = new List<Cell>(cells);
		this.sum = sum;
		FillCombinations();
	}

	private void FillCombinations(){
		List<int[]> combos = new List<int[]>();
		List<int[]> tempList = new List<int[]>();
		int[] firstCombo = new int[cells.Count];
		for(int i = 0; i < cells.Count; i++){
			firstCombo[i] = 1;
		
		}
		combos.Add(firstCombo);

		for(int pos = 0; pos < cells.Count; pos++){
			tempList.Clear();
			foreach(int[] combo in combos){
				for(int i = 1; i <= 9; i++){
					combo[pos] = i;
					if(CheckComboBeginning(combo, pos+1)){
						tempList.Add((int[])combo.Clone());
					}
				}	
			}			
			List<int[]> t = tempList;
			tempList = combos;
			combos = t;		
		}
		combinations = combos;
	}

	private bool CheckComboBeginning(int[] combo, int positions){
		int sum = 0;
		for(int i = 0; i< positions; i++){
			sum += combo[i];
			if(!cells[i].CheckFor(combo[i])){
				return false;
			}
		}

		if(sum > this.sum || (positions == cells.Count && sum != this.sum)){
			return false;
		}

		for(int i = 0;i < positions; i++){
			for(int j = i+1; j < positions; j++){
				if(combo[i] == combo[j]){
					return false;
				}
			}
		}

		return true;
	}

	private bool CheckCombo(int[] combo){
		 for(int i = 0; i < combo.Length; i++){
			if(!cells[i].CheckFor(combo[i])){
				return false;
			}
		 }
		 return true;	
	}

}
