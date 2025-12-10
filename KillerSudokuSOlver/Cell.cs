using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace KillerSudokuSOlver;
internal class Cell {
	public int possibilities = ~0;
	
	public void SetNumber(int n){
		possibilities = 1<<(n-1); 
	}

	public void ApplyMask(int mask){
		possibilities = possibilities & mask;
	}

	public bool CheckFor(int number){
		return (possibilities & (1<<(number-1))) != 0;	
	}

	public int CountPosibilities(){
		int result = 0;
		for (int i = 0; i < 9; i++){
			if((possibilities & (1<<i)) != 0){
				result++;
			}
		}
		return result;
	}

	public int GetNumber(){
		for (int i = 0; i < 9; i++){
			if((possibilities & (1<<i)) != 0){
				return i+1;
			}
		}
		return -1;
	}
}
