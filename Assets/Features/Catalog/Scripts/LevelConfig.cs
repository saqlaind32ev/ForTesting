using UnityEngine;

namespace Catalog
{
	[CreateAssetMenu(fileName = "LevelDataInfoSO", menuName = "DataSO/Level/LevelDataInfoSO")]
	public class LevelConfig : ScriptableObject
	{
		[SerializeField] private DifficultyLevel Difficulty;
		[SerializeField] private int LevelId;
		
		public DifficultyLevel DifficultyLevel => Difficulty;
		public int LevelIdNumber => LevelId;
	}
}
