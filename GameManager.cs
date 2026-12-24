using UnityEngine;
using System;

namespace IslandEmpire {
    [Serializable] public class GameState {
        public int coins = 1200;
        public int gems = 25;
        public int level = 1;
        public int xp = 0;
        public int population = 0;
        public int happiness = 75;
        public int wood = 80;
        public int stone = 50;
        public int food = 60;
    }

    public class GameManager : MonoBehaviour {
        public static GameManager I;
        public GameState State = new GameState();
        public event Action Changed;
        float tick;
        public void Initialize() {
            I = this;
            FindObjectOfType<SaveManager>().Load();
            Changed?.Invoke();
        }
        void Update() {
            tick += Time.deltaTime;
            if (tick >= 15f) {
                tick = 0;
                int income = 0, upkeep = 0, people = 0;
                foreach (var b in FindObjectsOfType<Building>()) {
                    income += b.Def.income * b.level;
                    upkeep += b.Def.upkeep * b.level;
                    people += b.Def.population * b.level;
                }
                State.coins += income - upkeep;
                State.population = people;
                State.xp += Mathf.Max(1, income / 5);
                if (State.xp >= State.level * 100) {
                    State.xp -= State.level * 100; State.level++;
                    State.coins += 150;
                }
                Changed?.Invoke();
                FindObjectOfType<SaveManager>().Save();
            }
        }
        public bool Spend(int amount) {
            if (State.coins < amount) return false;
            State.coins -= amount; Changed?.Invoke(); return true;
        }
        public void AddCoins(int amount) { State.coins += amount; Changed?.Invoke(); }
    }
}
