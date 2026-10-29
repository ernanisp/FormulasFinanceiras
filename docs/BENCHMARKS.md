# Benchmarks: 1.3.1 × atual

Medição de 25/09/2026, projeto `ferramentas/Benchmarks` (BenchmarkDotNet 0.15.8, Release). A
linha base de cada grupo é o pacote original `FinancialFormulas 1.3.1`, chamado pelo mesmo nome.

```
Windows 11 (10.0.26200), Intel Core i7-14700T 1.30GHz, .NET 10.0.12 (SDK 10.0.401), X64 RyuJIT x86-64-v3
```

| Grupo | Versão | Média | Razão | Alocação |
|---|---|---:|---:|---:|
| `ValorFuturo(1000; 4%; 10)` | 1.3.1 | 74,40 ns | 1,00 | — |
| | atual | 73,34 ns | 0,99 | — |
| `ParcelaPrice(250000; 1%; 360)` | 1.3.1 | 123,73 ns | 1,00 | — |
| | atual | 651,80 ns | **5,27** | — |
| `PrecoZeroCupom(1000; 10%; 2,5)` | 1.3.1 | 126,40 ns | 1,00 | — |
| | atual | 177,90 ns | 1,41 | — |
| `VPL(5 fluxos)` | 1.3.1 | 662,48 ns | 1,00 | 192 B |
| | atual (`ICollection`) | 499,68 ns | 0,75 | 296 B |
| | núcleo (`ReadOnlySpan`) | 420,63 ns | **0,63** | **0 B** |
| `VPL(360 fluxos)` | 1.3.1 | 56.914 ns | 1,00 | 11.552 B |
| | atual (`ICollection`) | 50.088 ns | 0,88 | 17.336 B |
| | núcleo (`ReadOnlySpan`) | 49.608 ns | **0,87** | **0 B** |
| `MediaGeometrica(5 retornos)` | 1.3.1 | 203,88 ns | 1,00 | 192 B |
| | atual | 271,87 ns | 1,33 | 296 B |
| `LiquidezCorrente(1500; 1000)` | 1.3.1 | 26,00 ns | 1,00 | — |
| | atual | 35,59 ns | 1,37 | — |

## Leitura

- **Precisão custa tempo onde o expoente é grande.** A potência exata faz ~2·log₂(n)
  multiplicações de `decimal`. Com n = 360, a parcela Price fica 5,3× mais lenta (0,65 µs contra
  0,12 µs), em troca de ~28 dígitos em vez de ~15. Com n = 10 o custo empata com `Math.Pow`.
- **VPL ficou mais rápido.** O fator de desconto é acumulado período a período, em vez de um
  `Math.Pow` por fluxo. O núcleo sobre `ReadOnlySpan<decimal>` não aloca nada, enquanto a API
  original com `ICollection` faz boxing de cada fluxo.
- **A validação custa ~10 ns por chamada** nas razões simples (26 → 36 ns).
- **A conversão de `ICollection` aloca mais que antes** (296 B contra 192 B em 5 elementos),
  porque copia para um `decimal[]` validado. Quem precisa de desempenho usa a API nova com `Span`
  (pública na Fase 5).

Nenhum caso passou de 1 µs, exceto o VPL de 360 fluxos, que já custava 57 µs no 1.3.1.

## Como reproduzir

```bash
cd ferramentas/Benchmarks
dotnet run -c Release -- --filter "*"
```
