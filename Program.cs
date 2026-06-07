using System;

namespace BlockchainDemo;

class Program
{
  static void Main(string[] args)
  {
    Blockchain blockchain = new Blockchain();

    blockchain.AddBlock(new Block(1, DateTime.Now, "Block 1 Data", ""));
    blockchain.AddBlock(new Block(2, DateTime.Now, "Block 2 Data", ""));

    foreach (var block in blockchain.Chain)
    {
      Console.WriteLine($"Index: {block.Index}");
      Console.WriteLine($"Timestamp: {block.Timestamp}");
      Console.WriteLine($"Data: {block.Data}");
      Console.WriteLine($"Previous Hash: {block.PreviousHash}");
      Console.WriteLine($"Hash: {block.Hash}");
      Console.WriteLine();
    }
  }
}