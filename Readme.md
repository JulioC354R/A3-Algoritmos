# Relatório de Análise de Algoritmos de Busca em Grafos

---
### Grafico de Comparação de Desempenho dos Algoritmos

![Texto alternativo](./graph.jpg)

### Tabela de Resultados Consolidados

Os resultados, medidos para encontrar uma rota da **ORIGEM: (0,0)** ao **DESTINO: (2,2)**, foram consolidados para análise:

| Algoritmo | Heurística | Custo | Caminho Ótimo? | Nós Expandidos | Tempo (ms) |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **A\*** | Euclidiana | **7** | Sim | 9 | **0,06** |
| **A\*** | Manhattan | **7** | Sim | 9 | 0,31 |
| **Dijkstra** | N/A | **7** | Sim | 9 | 6,11 |
| **DFS** | N/A | 12 | Não | **5** | 1,46 |
| **BFS** | N/A | 12 | Não | 9 | 3,34 |
| **Greedy** | Euclidiana | 12 | Não | 6 | 0,32 |
| **Greedy** | Manhattan | 13 | Não | 7 | 4,16 |

---

### a. Para os Casos em que Há Heurística, Ela Foi Determinante para os Resultados?

Sim, a heurística foi **determinante** para influenciar a **otimalidade** do custo e a **eficiência temporal** dos resultados.

* **Algoritmo A\***: A heurística foi crucial para garantir o **custo mínimo (Custo 7)**. A diferença de desempenho entre as heurísticas é notável: $A^*$ com **Euclidiana (0,06 ms)** foi significativamente mais rápido que $A^*$ com Manhattan (0,31 ms), indicando que a Euclidiana forneceu um melhor direcionamento.
* **Greedy Best-First Search (GBFS)**: No GBFS, que se baseia apenas na heurística, foram encontrados caminhos **subótimos** (Custos 12 e 13). A versão Euclidiana (Custo 12) superou a Manhattan (Custo 13) em qualidade de caminho e velocidade, mostrando que a qualidade da heurística afeta o desempenho, mesmo em algoritmos não ótimos.

---

### b. Algum dos Algoritmos Apresentou Melhor Performance?

A melhor performance é avaliada pelo equilíbrio entre **otimalidade (custo)** e **eficiência (tempo)**.

#### 1. Melhor Desempenho em Custo (Otimalidade)

* **Vencedores:** **Dijkstra** e **A\***. Ambos são os únicos que encontraram o **Custo Mínimo de 7**, confirmando que são algoritmos projetados para garantir o caminho ótimo (o Dijkstra sem heurística e o $A^*$ com heurísticas admissíveis).

#### 2. Melhor Desempenho em Eficiência

* **Vencedor Global (Tempo):** **A\* com Heurística Euclidiana (0,06 ms)**. Este resultado demonstra a superioridade do $A^*$ em combinar otimalidade com eficiência, utilizando a heurística para guiar a busca e reduzir o tempo de processamento.
* **Buscas Cegas**: O **DFS** encontrou o destino expandindo o menor número de nós (**5**) de todos os algoritmos. No entanto, o **Custo de 12** encontrado por DFS e BFS mostra que eles sacrificam a qualidade do caminho pela simplicidade da busca. O Dijkstra, embora ótimo, é o mais lento (6,11 ms) devido à sobrecarga da Fila de Prioridade.

---

### c. O Tamanho do Grafo Testado Impacta a Performance dos Algoritmos?

Sim, o tamanho do grafo impacta a performance.

* **Dijkstra vs. A\***: Mesmo neste grafo pequeno, o **Dijkstra (6,11 ms)** foi o mais lento, pois precisa processar todo o grafo para garantir a otimalidade. O **A\* (0,06 ms)** é exponencialmente mais rápido, pois usa a heurística para podar o espaço de busca. Em **grafos maiores**, o tempo do Dijkstra cresceria drasticamente, enquanto o $A^*$ manteria uma taxa de crescimento muito menor, provando que o $A^*$ é o algoritmo ótimo mais escalável.
* **Buscas Cegas**: Em grafos maiores, o **BFS** aumentaria significativamente o uso de memória (pois guarda a fila de nós visitados), enquanto o **DFS** correria o risco de expandir caminhos longos e improdutivos, aumentando o tempo para encontrar o destino.