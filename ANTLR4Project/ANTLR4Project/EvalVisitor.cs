using System;
using System.Collections.Generic;
using System.Text;

namespace ANTLR4Project
{
    public class EvalVisitor : CalcBaseVisitor<double>
    {
        private readonly Dictionary<string, double> _memory = new();

        public override double VisitStat(CalcParser.StatContext ctx)
        {
            if (ctx.expr() == null)
                return 0;

            var value = Visit(ctx.expr());

            if (ctx.ID() != null)
            {
                var name = ctx.ID().GetText();
                _memory[name] = value;
                Console.WriteLine($"{name} = {value}");
                return value;
            }

            return value;
        }

        public override double VisitExpr(CalcParser.ExprContext ctx)
        {
            if (ctx.INT() != null)
                return double.Parse(ctx.INT().GetText());

            if (ctx.ID() != null)
            {
                var name = ctx.ID().GetText();
                if (_memory.TryGetValue(name, out var val))
                    return val;

                Console.WriteLine($"Erro: variável '{name}' não definida.");
                return 0;
            }

            if (ctx.ChildCount == 3 && ctx.GetChild(0).GetText() == "(")
                return Visit(ctx.expr(0));

            var left = Visit(ctx.expr(0));
            var right = Visit(ctx.expr(1));

            return ctx.op.Text switch
            {
                "*" => left * right,
                "/" => right != 0 ? left / right : throw new DivideByZeroException(),
                "+" => left + right,
                "-" => left - right,
                _ => throw new InvalidOperationException($"Operador desconhecido: {ctx.op.Text}")
            };
        }
    }
}
