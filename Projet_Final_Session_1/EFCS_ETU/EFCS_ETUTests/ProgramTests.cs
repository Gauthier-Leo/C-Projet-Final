using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TP3;

namespace Tests
{
    [TestClass()]
    public class ProgramTests
    {
        //TODO:
        //Ces tests doivent être obligatoirement décommentés et non modifiés
        //Il doivent compiler, donc il faudra créer chaque fonction (entête compatible)

        

        #region RemovePokemonsByExperience
        [TestMethod()]
        public void t_01_RemovePokemonsByExperience_FromEmptyArray_ShouldReturnEmptyArray()
        {
            // Arrange
            // On prépare un tableau vide de Pokemons
            Pokemon[] allPokemons = new Pokemon[0];
            const int ANY_EXPERIENCE_TO_DELETE = 50;

            // Act
            // On essaie d'enlever un Type dans un tableau vide de Pokemons
            Pokemon[] result = Program.RemovePokemonsByExperience(allPokemons, ANY_EXPERIENCE_TO_DELETE);

            // Assert
            // La fonction a retourné un tableau vide de Pokemons, tel qu'attendu
            CollectionAssert.AreEqual(new Pokemon[0], result);
        }
        [TestMethod()]
        public void t_02_RemovePokemonsByExperience_FromSingleElementTypeNotPresent_ShouldReturnSameArray()
        {
            // Arrange
            // On prépare un tableau avec 1 Pokemon
            const int ANY_EXPERIENCE = 50;
            Pokemon[] allPokemons = new Pokemon[1] { new Pokemon() };
            allPokemons[0].Experience = ANY_EXPERIENCE + 1;
            allPokemons[0].Type = 0;
            allPokemons[0].Level = 0;
            allPokemons[0].Nature = 0;
            allPokemons[0].Name = "ANY_NAME";

            // Act
            // On essaie d'enlever un Type qui n'est pas dans notre tableau
            Pokemon[] result = Program.RemovePokemonsByExperience(allPokemons, ANY_EXPERIENCE);

            // Assert
            // La fonction a retourné le tableau de Pokemons intact, tel qu'attendu 
            CollectionAssert.AreEqual(allPokemons, result);
        }
        [TestMethod()]
        public void t_03_RemovePokemonsByExperience_FromSingleElementTypePresent_ShouldReturnEmptyArray()
        {
            // Arrange
            // On prépare un tableau avec 1 Pokemon
            const int ANY_EXPERIENCE = 50;
            Pokemon[] allPokemons = new Pokemon[1] { new Pokemon() };
            allPokemons[0].Experience = ANY_EXPERIENCE;
            allPokemons[0].Type = 0;
            allPokemons[0].Level = 0;
            allPokemons[0].Nature = 0;
            allPokemons[0].Name = "ANY_NAME";

            // Act
            // On essaie d'enlever un Type qui est dans notre tableau
            Pokemon[] result = Program.RemovePokemonsByExperience(allPokemons, ANY_EXPERIENCE);

            // Assert
            // La fonction a retiré le Pokemon et renvoie un tableau de Pokemons vide, tel qu'attendu
            CollectionAssert.AreEqual(new Pokemon[0], result);
        }

        [TestMethod()]
        public void t_04_RemovePokemonsByExperience_FromMultipleElementsTypePresentAtBeginning_ShouldRemoveType()
        {
            // Arrange
            // On prépare un tableau avec 10 Pokemons
            const int EXPERIENCE = 0;
            const int NB_POKEMONS = 9;            
            Pokemon[] allPokemons = new Pokemon[NB_POKEMONS];
            Pokemon[] expectedPokemons = new Pokemon[0];

            for (int i = 0; i < NB_POKEMONS; i++)
            {
                allPokemons[i] = new Pokemon();
                allPokemons[i].Experience = i / 3;
                allPokemons[i].Type = 0;
                allPokemons[i].Level = 0;
                allPokemons[i].Nature = 0;
                allPokemons[i].Name = $"Name{i / 3}";
                if (allPokemons[i].Experience != EXPERIENCE)
                {
                    expectedPokemons = Append(expectedPokemons, allPokemons[i]);
                }
            }
            // Act
            // On essaie d'enlever un Type qui est dans notre tableau au début du tableau
            Pokemon[] result = Program.RemovePokemonsByExperience(allPokemons, EXPERIENCE);

            // Assert
            // La fonction a retiré les Pokemons, tel qu'attendu
            Assert.IsTrue(CompareArraysByNames(result, expectedPokemons));  
        }

        

        [TestMethod()]
        public void t_05_RemovePokemonsByExperience_FromMultipleElementsTypePresentInTheMiddle_ShouldRemoveType()
        {
            // Arrange
            // On prépare un tableau avec 10 Pokemons
            const int EXPERIENCE = 1;
            const int NB_POKEMONS = 9;
            Pokemon[] allPokemons = new Pokemon[NB_POKEMONS];
            Pokemon[] expectedPokemons = new Pokemon[0];
            for (int i = 0; i < NB_POKEMONS; i++)
            {
                allPokemons[i] = new Pokemon();
                allPokemons[i].Experience = i / 3;
                allPokemons[i].Type = 0;
                allPokemons[i].Level = 0;
                allPokemons[i].Nature = 0;
                allPokemons[i].Name = $"Name{i / 3}";
                if (allPokemons[i].Experience != EXPERIENCE)
                {
                    expectedPokemons = Append(expectedPokemons, allPokemons[i]);
                }
            }
            // Act
            // On essaie d'enlever un Type qui est dans notre tableau au milieu
            Pokemon[] result = Program.RemovePokemonsByExperience(allPokemons, EXPERIENCE);

            // Assert
            // La fonction a retiré le Pokemon et renvoie un tableau de Pokemons vide, tel qu'attendu
            Assert.IsTrue(CompareArraysByNames(result, expectedPokemons));
        }
        [TestMethod()]
        public void t_06_RemovePokemonsByExperience_FromMultipleElementsTypePresentAtTheEnd_ShouldRemoveType()
        {
            // Arrange
            // On prépare un tableau avec 10 Pokemons
            const int EXPERIENCE = 2;
            const int NB_POKEMONS = 9;
            Pokemon[] allPokemons = new Pokemon[NB_POKEMONS];
            Pokemon[] expectedPokemons = new Pokemon[0];
            for (int i = 0; i < NB_POKEMONS; i++)
            {
                allPokemons[i] = new Pokemon();
                allPokemons[i].Experience = i / 3;
                allPokemons[i].Type = 0;
                allPokemons[i].Level = 0;
                allPokemons[i].Nature = 0;
                allPokemons[i].Name = $"Name{i / 3}";
                if (allPokemons[i].Experience != EXPERIENCE)
                {
                    expectedPokemons = Append(expectedPokemons, allPokemons[i]);
                }
            }
            // Act
            // On essaie d'enlever un Type qui est dans notre tableau à la fin
            Pokemon[] result = Program.RemovePokemonsByExperience(allPokemons, EXPERIENCE);

            // Assert
            // La fonction a retiré le Pokemon et renvoie un tableau de Pokemons vide, tel qu'attendu
            Assert.IsTrue(CompareArraysByNames(result, expectedPokemons));
        }
        
        #endregion
      
        #region RemovePokemonsByLevel
        [TestMethod()]
        public void t_07_RemovePokemonsByLevel_FromEmptyArray_ShouldReturnEmptyArray()
        {
            //Même test que le t_01, avec le Level
            // Arrange
            Pokemon[] allPokemons = new Pokemon[0];
            const int ANY_LEVEL_TO_DELETE = 1000;

            // Act
            Pokemon[] result = Program.RemovePokemonsByLevel(allPokemons, ANY_LEVEL_TO_DELETE);

            // Assert
            CollectionAssert.AreEqual(new Pokemon[0], result);
        }
        [TestMethod()]
        public void t_08_RemovePokemonsByLevel_FromSingleElementLevelNotPresent_ShouldReturnSameArray()
        {
            //Même test que le t_02, avec le Level
            // Arrange
            const int ANY_LEVEL = 1000;
            Pokemon[] allPokemons = new Pokemon[1] { new Pokemon() };
            allPokemons[0].Experience = 0;
            allPokemons[0].Type = 0;
            allPokemons[0].Level = ANY_LEVEL + 1;
            allPokemons[0].Nature = 0;
            allPokemons[0].Name = "ANY_NAME";

            // Act
            Pokemon[] result = Program.RemovePokemonsByLevel(allPokemons, ANY_LEVEL);

            // Assert
            CollectionAssert.AreEqual(allPokemons, result);
        }
        [TestMethod()]
        public void t_09_RemovePokemonsByLevel_FromSingleElementLevelPresent_ShouldReturnEmptyArray()
        {
            //Même test que le t_03, avec le Level
            // Arrange
            const int ANY_LEVEL = 1000;
            Pokemon[] allPokemons = new Pokemon[1] { new Pokemon() };
            allPokemons[0].Experience = 0;
            allPokemons[0].Type = 0;
            allPokemons[0].Level = ANY_LEVEL;
            allPokemons[0].Nature = 0;
            allPokemons[0].Name = "ANY_NAME";

            // Act
            Pokemon[] result = Program.RemovePokemonsByLevel(allPokemons, ANY_LEVEL);

            // Assert
            CollectionAssert.AreEqual(new Pokemon[0], result);
        }

        [TestMethod()]
        public void t_10_RemovePokemonsByLevel_FromMultipleElementsLevelPresentAtBeginning_ShouldRemoveLevel()
        {
            //Même test que le t_04, avec le Level
            // Arrange
            const int ANY_LEVEL = 1000;
            const int NB_POKEMONS = 9;
            Pokemon[] allPokemons = new Pokemon[NB_POKEMONS];
            Pokemon[] expectedPokemons = new Pokemon[0];
            for (int i = 0; i < NB_POKEMONS; i++)
            {
                allPokemons[i] = new Pokemon();
                allPokemons[i].Experience = 0;
                allPokemons[i].Type = 0;
                allPokemons[i].Level = i / 3 + ANY_LEVEL;
                allPokemons[i].Nature = 0;
                allPokemons[i].Name = $"Name{i / 3}";
                if (allPokemons[i].Level != ANY_LEVEL)
                {
                    expectedPokemons = Append(expectedPokemons, allPokemons[i]);
                }
            }
            // Act
            Pokemon[] result = Program.RemovePokemonsByLevel(allPokemons, ANY_LEVEL);

            // Assert
            Assert.IsTrue(CompareArraysByNames(result, expectedPokemons));
        }

        [TestMethod()]
        public void t_11_RemovePokemonsByLevel_FromMultipleElementLevelPresentInTheMiddle_ShouldRemoveLevel()
        {
            //Même test que le t_05, avec le Level
            // Arrange
            const int ANY_LEVEL = 1000;
            const int NB_POKEMONS = 9;
            Pokemon[] allPokemons = new Pokemon[NB_POKEMONS];
            Pokemon[] expectedPokemons = new Pokemon[0];
            for (int i = 0; i < NB_POKEMONS; i++)
            {
                allPokemons[i] = new Pokemon();
                allPokemons[i].Experience = 0;
                allPokemons[i].Type = 0;
                allPokemons[i].Level = i / 3 + ANY_LEVEL;
                allPokemons[i].Nature = 0;
                allPokemons[i].Name = $"Name{i / 3}";
                if (allPokemons[i].Level != ANY_LEVEL + 1)
                {
                    expectedPokemons = Append(expectedPokemons, allPokemons[i]);
                }
            }
            // Act
            Pokemon[] result = Program.RemovePokemonsByLevel(allPokemons, ANY_LEVEL + 1);

            // Assert
            Assert.IsTrue(CompareArraysByNames(result, expectedPokemons));
        }
        [TestMethod()]
        public void t_12_RemovePokemonsByLevel_FromMultipleElementsLevelPresentAtTheEnd_ShouldRemoveLevel()
        {
            //Même test que le t_06, avec le Experience
            // Arrange
            const int ANY_LEVEL = 1000;
            const int NB_POKEMONS = 9;
            Pokemon[] allPokemons = new Pokemon[NB_POKEMONS];
            Pokemon[] expectedPokemons = new Pokemon[0];
            for (int i = 0; i < NB_POKEMONS; i++)
            {
                allPokemons[i] = new Pokemon();
                allPokemons[i].Experience = 0;
                allPokemons[i].Type = 0;
                allPokemons[i].Level = i / 3 + ANY_LEVEL;
                allPokemons[i].Nature = 0;
                allPokemons[i].Name = $"Name{i / 3}";
                if (allPokemons[i].Level != ANY_LEVEL + 2)
                {
                    expectedPokemons = Append(expectedPokemons, allPokemons[i]);
                }
            }
            // Act
            Pokemon[] result = Program.RemovePokemonsByLevel(allPokemons, ANY_LEVEL + 2);

            // Assert
            Assert.IsTrue(CompareArraysByNames(result, expectedPokemons));
        }
        #endregion
        
        #region RemovePokemon
        [TestMethod()]
        public void t_13_RemovePokemon_FromEmptyArray_ShouldReturnEmptyArray()
        {
            // Arrange
            //On créer un tableau vide de Pokemons
            Pokemon[] allPokemons = new Pokemon[0];
            const int ANY_INDEX = 99;

            // Act
            //On tente d'enlever un index non présent
            Pokemon[] result = Program.RemovePokemon(allPokemons, ANY_INDEX);

            // Assert
            // La fonction a retourné un tableau vide de Pokemons, tel qu'attendu
            CollectionAssert.AreEqual(new Pokemon[0], result);
        }

        [TestMethod()]
        public void t_14_RemovePokemon_FromSingleElementPokemonNotPresent_ShouldReturnSameArray()
        {
            // Arrange
            //On crée un Pokemon
            const int ANY_INDEX = 99;
           
            Pokemon[] allPokemons = new Pokemon[1] { new Pokemon() };
            allPokemons[0].Experience = 0;
            allPokemons[0].Type = 0;
            allPokemons[0].Level = 0;
            allPokemons[0].Nature = 0;
            allPokemons[0].Name = "ANY_NAME";

            // Act
            //On tente d'enlever un index qui n'est pas présent
            Pokemon[] result = Program.RemovePokemon(allPokemons, ANY_INDEX);

            // Assert
            //Le tableau retourné est intact
            CollectionAssert.AreEqual(allPokemons, result);
        }

        [TestMethod()]
        public void t_15_RemovePokemon_FromSingleElementPokemonPresent_ShouldReturnEmptyArray()
        {
            // Arrange
            //On crée un Pokemon
            const int INDEX = 0;

            Pokemon[] allPokemons = new Pokemon[1] { new Pokemon() };
            allPokemons[0].Experience = 0;
            allPokemons[0].Type = 0;
            allPokemons[0].Level = 0;
            allPokemons[0].Nature = 0;
            allPokemons[0].Name = "ANY_NAME";

            // Act
            //On tente d'enlever un index présent dans le tableau
            Pokemon[] result = Program.RemovePokemon(allPokemons, INDEX);

            // Assert
            //Le tableau retourné est vide
            CollectionAssert.AreEqual(new Pokemon[0], result);
        }

        [TestMethod()]
        public void t_16_RemovePokemon_FromMultipleElementsIndexAtBeginning_ShouldRemovePokemon()
        {
            // Arrange
            // On prépare un tableau avec 10 Pokemons
            const int NB_POKEMONS = 10;
            Pokemon[] allPokemons = new Pokemon[NB_POKEMONS];
            Pokemon[] expectedPokemons = new Pokemon[0];
            const int INDEX = 0;
            for (int i = 0; i < NB_POKEMONS; i++)
            {
                allPokemons[i] = new Pokemon();
                allPokemons[i].Experience = 50;
                allPokemons[i].Type = i / 3 + 1;
                allPokemons[i].Level = 0;
                allPokemons[i].Nature = 0;
                allPokemons[i].Name = $"Name{i / 3}";
                if (i != INDEX)
                {
                    expectedPokemons = Append(expectedPokemons, allPokemons[i]);
                }
            }
            // Act
            // On essaie d'enlever l'index du début
            Pokemon[] result = Program.RemovePokemon(allPokemons, INDEX);

            // Assert
            // La fonction a retiré le Pokemon du tableau
            Assert.IsTrue(CompareArraysByNames(result, expectedPokemons));
        }

        [TestMethod()]
        public void t_17_RemovePokemon_FromMultipleElementsIndexInTheMiddle_ShouldRemovePokemon()
        {
            // Arrange
            // On prépare un tableau avec 10 Pokemons
            const int NB_POKEMONS = 10;
            Pokemon[] allPokemons = new Pokemon[NB_POKEMONS];
            Pokemon[] expectedPokemons = new Pokemon[0];
            const int INDEX = NB_POKEMONS/2;
            for (int i = 0; i < NB_POKEMONS; i++)
            {
                allPokemons[i] = new Pokemon();
                allPokemons[i].Experience = 50;
                allPokemons[i].Type = i / 3 + 1;
                allPokemons[i].Level = 0;
                allPokemons[i].Nature = 0;
                allPokemons[i].Name = $"Name{i / 3}";
                if (i != INDEX)
                {
                    expectedPokemons = Append(expectedPokemons, allPokemons[i]);
                }
            }
            // Act
            // On essaie d'enlever un Pokemon au milieu du tableau
            Pokemon[] result = Program.RemovePokemon(allPokemons, INDEX);

            // Assert
            // La fonction a retiré le Pokemon du tableau
            Assert.IsTrue(CompareArraysByNames(result, expectedPokemons));
        }
        [TestMethod()]
        public void t_18_RemovePokemon_FromMultipleElementsIndexInTheMiddle_ShouldRemovePokemon()
        {
            // Arrange
            // On prépare un tableau avec 10 Pokemons
            const int NB_POKEMONS = 10;
            Pokemon[] allPokemons = new Pokemon[NB_POKEMONS];
            Pokemon[] expectedPokemons = new Pokemon[0];
            const int INDEX = NB_POKEMONS - 1;
            for (int i = 0; i < NB_POKEMONS; i++)
            {
                allPokemons[i] = new Pokemon();
                allPokemons[i].Experience = 50;
                allPokemons[i].Type = i / 3 + 1;
                allPokemons[i].Level = 0;
                allPokemons[i].Nature = 0;
                allPokemons[i].Name = $"Name{i / 3}";
                if (i != INDEX)
                {
                    expectedPokemons = Append(expectedPokemons, allPokemons[i]);
                }
            }
            // Act
            // On essaie d'enlever le Pokemon à la fin du tableau
            Pokemon[] result = Program.RemovePokemon(allPokemons, INDEX);

            // Assert
            // La fonction a retiré le Pokemon du tableau
            Assert.IsTrue(CompareArraysByNames(result, expectedPokemons));
        }
        #endregion

        #region SortPokemonsByType
        [TestMethod()]
        public void t_19_SortPokemons_MultipleElementArrayDescending_ShouldSortArray()
        {
            // Arrange
            // On prépare un tableau avec 10 Pokemons de Levels 1010 à 1001
            const int NB_POKEMONS = 10;
            Pokemon[] allPokemons = new Pokemon[NB_POKEMONS];
            Pokemon[] expectedPokemons = new Pokemon[0];
            for (int i = 0; i < NB_POKEMONS; i++)
            {
                allPokemons[i] = new Pokemon();
                allPokemons[i].Experience = 50;
                allPokemons[i].Type = 0;
                allPokemons[i].Level = 1000 + NB_POKEMONS - i;
                allPokemons[i].Nature = 0;
                allPokemons[i].Name = $"Name{i / 3}";

                expectedPokemons = PrePend(expectedPokemons, allPokemons[i]);

            }
            // Act
            // On sort le tableau par Type
            Program.SortPokemonsByLevel(allPokemons);

            // Assert
            // La fonction a trié les Pokemons par Type tel qu'attendu
            Assert.IsTrue(CompareArraysByNames(allPokemons, expectedPokemons));
        }

        [TestMethod()]
        public void t_20_SortPokemons_MultipleElementArrayAscending_ShouldPreserveArray()
        {
            // Arrange
            // On prépare un tableau avec 10 Pokemons de Levels 1001 à 1010
            const int NB_POKEMONS = 10;
            Pokemon[] allPokemons = new Pokemon[NB_POKEMONS];
            Pokemon[] expectedPokemons = new Pokemon[0];
            for (int i = 0; i < NB_POKEMONS; i++)
            {
                allPokemons[i] = new Pokemon();
                allPokemons[i].Experience = 50;
                allPokemons[i].Type = 0;
                allPokemons[i].Level = 1000 + i + 1;
                allPokemons[i].Nature = 0;
                allPokemons[i].Name = $"Name{i / 3}";

                expectedPokemons = Append(expectedPokemons, allPokemons[i]);

            }
            // Act
            // On sort le tableau par Type
            Program.SortPokemonsByLevel(allPokemons);

            // Assert
            // Le tableau reste intact, tel qu'attendu
            Assert.IsTrue(CompareArraysByNames(allPokemons, expectedPokemons));
        }

        [TestMethod()]
        public void t_21_SortPokemons_SingleElementArrayAscending_ShouldPreserveArray()
        {
            // Arrange
            // On prépare un tableau avec 1 Pokemons de Level 1020

            Pokemon[] allPokemons = new Pokemon[0];
            Pokemon[] expectedPokemons = new Pokemon[0];
            Pokemon Pokemon = new Pokemon();
            Pokemon.Experience = 0;
            Pokemon.Type = 0;
            Pokemon.Level = 1020;
            Pokemon.Nature = 0;
            Pokemon.Name = "ANY_NAME";
            allPokemons = Append(allPokemons, Pokemon);
            expectedPokemons = Append(expectedPokemons, Pokemon);
                        
            // Act
            // On sort le tableau par Type
            Program.SortPokemonsByLevel(allPokemons);

            // Assert
            // Le tableau reste intact, tel qu'attendu
            Assert.IsTrue(CompareArraysByNames(allPokemons, expectedPokemons));
        }

        [TestMethod()]
        public void t_22_SortPokemons_FromEmptyArray_ShoulReturnEmptyArray()
        {
            // Arrange
            // On prépare un tableau vide de Pokemons

            Pokemon[] allPokemons = new Pokemon[0];
            Pokemon[] expectedPokemons = new Pokemon[0];
     
            // Act
            // On sort le tableau par Type
            Program.SortPokemonsByLevel(allPokemons);

            // Assert
            // Le tableau reste vide, tel qu'attendu
            Assert.IsTrue(CompareArraysByNames(allPokemons, expectedPokemons));
        }
        #endregion

        

        //Fonctions utilitaires pour les tests
        private Pokemon[] Append(Pokemon[] array, Pokemon Pokemon)
        {
            Pokemon[] newArray = new Pokemon[array.Length + 1];
            for (int i = 0; i < array.Length; i++)
            {
                newArray[i] = array[i];
            }
            newArray[array.Length] = Pokemon;

            return newArray;

        }

        private Pokemon[] PrePend(Pokemon[] array, Pokemon Pokemon)
        {
            Pokemon[] newArray = new Pokemon[array.Length + 1];
            for (int i = newArray.Length - 1; i > 0; i--)
            {
                newArray[i] = array[i - 1];
            }
            newArray[0] = Pokemon;

            return newArray;

        }

        private bool CompareArraysByNames(Pokemon[] firstArray, Pokemon[] secondArray)
        {
            bool areEqual = true;
            int i = 0;
            if (firstArray.Length != secondArray.Length)
            {
                areEqual = false;
            }
            else
            {
                while (i < firstArray.Length)
                {
                    if (firstArray[i].Name != secondArray[i].Name)
                    {
                        areEqual = false;
                        break;
                    }
                    i++;
                }
            }

            return areEqual;
        }
        
    }
}