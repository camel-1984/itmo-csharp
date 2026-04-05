using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.TablePhase;
using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3.BattlePhase;

public class Battle : IBattle
{
    private readonly ITable _tableFirst;
    private readonly ITable _tableSecond;

    public Battle(ITable tableFirst, ITable tableSecond)
    {
        _tableFirst = tableFirst ?? throw new ArgumentNullException(nameof(tableFirst));
        _tableSecond = tableSecond ?? throw new ArgumentNullException(nameof(tableSecond));

        _tableFirst = tableFirst.Clone();
        _tableSecond = tableSecond.Clone();
    }

    public BattleResult Fight()
    {
        bool isFirstPlayerTurn = true;

        while (true)
        {
            IReadOnlyList<ICreature> attackers;
            IReadOnlyList<ICreature> defenders;

            if (isFirstPlayerTurn)
            {
                attackers = _tableFirst.GetAttackingCreatures();
                defenders = _tableSecond.GetReceivingCreatures();
            }
            else
            {
                attackers = _tableSecond.GetAttackingCreatures();
                defenders = _tableFirst.GetReceivingCreatures();
            }

            if (attackers.Count == 0 && defenders.Count == 0)
            {
                return BattleResult.Draw();
            }

            if (attackers.Count > 0 && defenders.Count == 0)
            {
                return isFirstPlayerTurn ? BattleResult.FirstWin() : BattleResult.SecondWin();
            }

            if (attackers.Count == 0)
            {
                isFirstPlayerTurn = !isFirstPlayerTurn;
                continue;
            }

            int attackerIndex = RandomNumberGenerator.GetInt32(0, attackers.Count);
            int defenderIndex = RandomNumberGenerator.GetInt32(0, defenders.Count);

            ICreature attacker = attackers[attackerIndex];
            ICreature defender = defenders[defenderIndex];

            attacker.Attack(defender);

            isFirstPlayerTurn = !isFirstPlayerTurn;
        }
    }
}
