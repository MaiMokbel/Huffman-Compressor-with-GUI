#include <iostream>
#include <fstream>
#include <stdio.h>
#include <stdlib.h>
#include <string>
#include <stdbool.h>

#include <iomanip>

using namespace std;

class ProgressTracker 
//Credits for the hint on how to construct a progress tracker goes to Eng. Mahmoud Mokbel, Mai's brother.
{
	long long total_work = 0;
	long long work_done = 0;
	int last_percent = -1;

public:
	void init(long long total)
	{
		total_work = total;
		work_done = 0;
		last_percent = -1;
	}

	void update(long long increment = 1)
	{
		if (total_work <= 0)
		{
			return;
		}

		work_done += increment;
		int current_percent = ((work_done * 100) / total_work);

		if (current_percent != last_percent)
		{
			cout << "Progress: " << current_percent <<flush<< "% \r";  ///overwrite the previous precent, the flush is to show updates in gui
			last_percent = current_percent;
		}
	}
};
struct Code
{
	char* code;
	int len;
};

struct Ftable
{
	unsigned char byte;
	unsigned int freq;

};

void ferqtable(FILE* fin, Ftable* freqtable, int* existchar, int buffsize, ProgressTracker& progress)
{
	char* buff = new  char[buffsize];
	if (buff == NULL)
	{
		printf("Buffer in ftable=NULL\n");
		return;
	}
	for (int i = 0; i < 256; i++)
	{
		freqtable[i].byte = (unsigned char)i;   ///turns the 256 numbers into asciii
		freqtable[i].freq = 0;
	}
	long int Read;
	
	*existchar = 0;
	while ((Read = fread(buff, 1, buffsize, fin)))        ///read in chunks  /// also to avoid iof condition :)
	{
		
		progress.update(Read);
		for (long int i = 0; i < Read; i++)
		{

			if (freqtable[(unsigned char)buff[i]].freq == 0)  /// counts number of  existchar
			{
				(*existchar)++;
			}

			freqtable[(unsigned char)buff[i]].freq++;
		}
	}
	delete[] buff;
}

class huffman
{
public:
	unsigned char byte;
	unsigned int freq;
	huffman* left;
	huffman* right;

	// Constructor
	huffman(char x, int y)
	{
		byte = x;
		freq = y;
		left = NULL;
		right = NULL;
	}
};

class MainHeap         /// we  used  Dr NOUR  code  for  this  heap :)
{

	huffman** arr;     /// double pointer  3ashan it's array of pointers to huffman nodes
	int capacity;
	int size;

	int getLeftChildIndex(int parentIndex)
	{
		return 2 * parentIndex + 1;
	}
	int getRightChildIndex(int parentIndex)
	{
		return 2 * parentIndex + 2;
	}
	int getParentIndex(int childIndex)
	{
		return (childIndex - 1) / 2;
	}

	bool hasLeftChild(int parentIndex)
	{
		if (getLeftChildIndex(parentIndex) < size)
			return true;
		return false;
	}
	bool hasRightChild(int parentIndex)
	{
		if (getRightChildIndex(parentIndex) < size)
			return true;
		return false;
	}

	bool hasParent(int childIndex)
	{
		if (getParentIndex(childIndex) >= 0)
		{
			return true;
		}
		return false;
	}
	void swapNodes(int x, int y)
	{
		huffman* temp = arr[x];
		arr[x] = arr[y];
		arr[y] = temp;
	}
	void heapifyUp(int x)
	{
		while (x > 0)
		{
			int parent = getParentIndex(x);
			if (arr[x]->freq >= arr[parent]->freq)
			{
				break;
			}
			swapNodes(x, parent);
			x = parent;
		}

	}
	void heapifyDown(int x)
	{
		while (true)
		{
			int left = getLeftChildIndex(x);
			int right = getRightChildIndex(x);
			int smallest = x;

			if (left < size && arr[left]->freq < arr[smallest]->freq)
			{
				smallest = left;
			}

			if (right < size && arr[right]->freq < arr[smallest]->freq)
			{
				smallest = right;
			}
			if (smallest == x) { break; }

			swapNodes(x, smallest);
			x = smallest;
		}
	}
	void resizeHeap()
	{
		if (size < capacity)
			return;

		int newCapacity = capacity * 2;
		huffman** newH = new (std::nothrow) huffman * [newCapacity];
		if (newH == NULL)
		{
			return;
		}

		for (int i = 0; i < size; i++)
		{
			newH[i] = arr[i];
		}
		delete[] arr;
		arr = newH;
		capacity = newCapacity;
	}
public:

	MainHeap(int Capacity = 256)
	{

		capacity = Capacity;
		size = 0;
		arr = new huffman * [capacity];
	}

	~MainHeap()
	{
		delete[] arr;
	}

	void Add(huffman* item)
	{
		if (size == capacity)
		{
			resizeHeap();
		}
		arr[size] = item;
		heapifyUp(size);
		size++;
	}

	huffman* Poll()           /// betraga3 x  aly  howa node  , x is huffman node that is why its huffman* poll() :)
	{
		if (size == 0)
		{
			return NULL;
		}
		huffman* x = arr[0];
		arr[0] = arr[size - 1];
		size--;
		heapifyDown(0);

		return x;
	}

	bool isEmpty()
	{
		if (size == 0)
		{
			return true;
		}
		else
		{
			return false;
		}
	}

	int sizeheap()
	{
		return size;
	}

};

void CodeTable(huffman* root, char* code, int length, Code* table)
{
	if (root == NULL) ///tree is empty :)
	{
		return;
	}
	///path-accumulating DFS [pre-order traversal]
	if (root->left == NULL && root->right == NULL)
	{
		table[root->byte].code = new char[length + 1];
		for (int i = 0; i < length; i++)
		{
			table[root->byte].code[i] = code[i];
		}
		table[root->byte].code[length] = '\0';     //////
		table[root->byte].len = length;
		return;
	}
	if (root->left != NULL)
	{
		code[length] = '0';
		CodeTable(root->left, code, length + 1, table);
	}
	if (root->right != NULL)
	{
		code[length] = '1';
		CodeTable(root->right, code, length + 1, table);
	}
}

void buildHuffmanTree(huffman** root, Ftable* freqtable, int existchar)
{
	MainHeap heap(existchar);    /// initializing  the heap  with the actual number of characters
	for (int i = 0; i < 256; i++)   /// makes node for each exist character 
	{
		if (freqtable[i].freq > 0)
		{
			huffman* node = new huffman(freqtable[i].byte, freqtable[i].freq);
			heap.Add(node);
		}
	}
	/////////special case scr
	if ((existchar) == 1)
	{
		huffman* singleNode = heap.Poll();
		*root = new huffman(0, singleNode->freq);
		(*root)->left = singleNode;
		return;
	}

	while (heap.sizeheap() > 1)
	{
		huffman* left = heap.Poll();
		huffman* right = heap.Poll();
		huffman* parent = new huffman(0, left->freq + right->freq);
		parent->left = left;
		parent->right = right;
		heap.Add(parent);
	}
	*root = heap.Poll();  /// assign the root to the last node in the heap
}

void compresss(FILE* fin, FILE* fout, Code* table, int buffsize, ProgressTracker& progress)
{
	char* buff1 = new char[buffsize];   ///buff one for reading input 
	char* buff2 = new char[buffsize];  ///buff two for writing output
	if (buff1 == NULL || buff2 == NULL)
	{
		printf("Buffer=NULL in comp :(\n");
		return;
	}
	unsigned char byteBuffer = 0;
	int Count = 0;
	long  Read;
	long write = 0;

	fseek(fin, 0, SEEK_END);
	long fileSize = ftell(fin);
	fseek(fin, 0, SEEK_SET);
	long totalProcessed = 0;
	///save file size after ftable
	fwrite(&fileSize, sizeof(long), 1, fout);

	while ((Read = fread(buff1, 1, buffsize, fin)))
	{
		totalProcessed += Read;
		progress.update(Read);
		for (long i = 0; i < Read; i++)
		{
			unsigned char byte = buff1[i];
			char* code = table[byte].code;

			for (int j = 0; j < table[byte].len; j++)    ///bit-packing
			{
				char bit;
				if (code[j] == '1')
				{
					bit = 1;
				}
				else
				{
					bit = 0;
				}

				if (bit == 1)
				{
					byteBuffer = byteBuffer * 2 + 1;   ///left shift and add lsd=1
				}
				else
				{
					byteBuffer = byteBuffer * 2;          ///left shift and add lsd=0
				}
				Count++;

				if (Count == 8)                       /// transform every 8bit into byte
				{
					buff2[write++] = byteBuffer;
					if (write == buffsize) {
						fwrite(buff2, 1, buffsize, fout);
						write = 0;
					}

					byteBuffer = 0;
					Count = 0;
				}
			}
		}
	}
	if (Count > 0)    ///if there are remaining bits and the count != 8
	{
		for (int i = 0; i < (8 - Count); i++)
		{
			byteBuffer *= 2;
		}
		fwrite(&byteBuffer, 1, 1, fout);
		byteBuffer = 0;
		Count = 0;
	}
	if (write > 0) {
		fwrite(buff2, 1, write, fout);
	}
	delete[] buff1;
	delete[] buff2;
	cout << endl;
}

void decompresss(FILE* fin, FILE* fout, huffman* root, int buffsize)
{
	ProgressTracker progress;

	long size;
	fread(&size, 1, sizeof(long), fin);
	progress.init(size);
	unsigned char* buff1 = new unsigned char[buffsize];
	unsigned char* buff2 = new unsigned char[buffsize];

	if (buff1 == NULL || buff2 == NULL)
	{
		printf("Buffe in decompress=NULL :(\n");
		return;
	}

	long written = 0;
	long read1 = 0;
	long write = 0;
	huffman* current = root;

	while (written < size && (read1 = fread(buff1, 1, buffsize, fin)))
	{
		for (long i = 0; i < buffsize && written < size; i++) 
		{
			unsigned char byte = buff1[i];

			for (int j = 7; j >= 0 && written < size; j--)   ///goes through each bit msb -> lsb, we used ai help here as said in referernces in documentation
			{
				unsigned char bit;
				int power = 1;
				for (int k = 0; k < j; k++)
				{
					power *= 2;
				}
				if (byte >= power)
				{
					bit = 1;
					byte -= power;
				}
				else
				{
					bit = 0;
				}


				if (bit == 0)
					current = current->left;
				else
					current = current->right;

				if (!current->left && !current->right)
				{
					buff2[write++] = current->byte;
					written++;
					progress.update(1);
					current = root;
					if (write == buffsize)
					{
						fwrite(buff2, 1, buffsize, fout);
						write = 0;
					}

					if (written >= size)
						break;
				}
			}
		}
	}
	if (write > 0)
	{
		fwrite(buff2, 1, write, fout);
	}
	delete[] buff1;
	delete[] buff2;
	cout << endl;
}

void free_rec_huffman(huffman* node)
{
	if (node == NULL)
	{
		return;
	}
	free_rec_huffman(node->left);
	free_rec_huffman(node->right);
	delete node;
}

int main(int argc, char* argv[], char**)
{
	int i = 1;

	if (argc == 1)
	{
		printf("Argument error, Dr we followed your exact steps in the video :) the manual is the same \n");
		
		return -1;
	}

	int buffsize = 20480;  /// set as default 
	bool c = false;
	bool d = false;

	string FileinPath;
	string FileoutPath;
	FILE* fin;
	FILE* fout;
	int existchar;

	
	for (int i = 1; i < argc; i++)
	{
		if (strcmp(argv[i], "-b") == 0)
		{
			if (i + 1 < argc)
			{
				buffsize = atoi(argv[i + 1]);
				printf("Buffer size set to %d bytes\n", buffsize);
				i++; // increment next argument as it's the buffer size
			}
			else
			{
				printf("Error: -b requires a buffer size argument\n");
				return -1;
			}
		}
		if (strcmp(argv[i], "-c") == 0)
		{
			if (i + 1 < argc)
			{
				c = true;
				FileinPath = argv[i + 1];
			
				FileoutPath = FileinPath + ".ece2103";
				i += 1;
			}
			else
			{
				printf("Error: -c requires input filename\n");
				return -1;
			}
		}
		if (strcmp(argv[i], "-d") == 0)
		{
			if (i + 2 < argc)
			{
				d = true;
				FileinPath = argv[i + 1];
				FileoutPath = argv[i + 2];

				// Verify input has .ece2103 extension
				if (FileinPath.substr(FileinPath.size() - 8) != ".ece2103")
				{
					printf("you must use a file with .ece2103 extension\n");
					return -1;
				}
				i += 2;
			}
			else
			{
				printf(" -d argument requires input and output filenames\n");
				return -1;
			}
		}
	}

	Code table[256];
	char currCode[256];
	Ftable freqtable[256];
	huffman* root = NULL;

	/// Initialize the code table
	for (int i = 0; i < 256; i++)
	{
		table[i].code = NULL;
		table[i].len = 0;
	}

	if (c)
	{
		fin = fopen(FileinPath.c_str(), "rb");
		if (fin == NULL)
		{
			printf("Error: failed to open input file woops\n");
			return 1;
		}

		printf("Compressing in progress\n");
		fout = fopen(FileoutPath.c_str(), "wb");
		if (fout == NULL)
		{
			printf("Error: failed to open output file woops");
			fclose(fin);
			return 1;
		}

		ProgressTracker progress;             /// Initialize progress tracker in the main because it trackes first  freqtable then continue on  tracking the progress in  compresss
		fseek(fin, 0, SEEK_END);
		long long fileSize = ftell(fin);
		fseek(fin, 0, SEEK_SET);
		progress.init(fileSize * 2);         /// *2 3ashan we are reading the file twice

		ferqtable(fin, freqtable, &existchar, buffsize, progress);

		/// Save the count of existchar
		fwrite(&existchar, sizeof(int), 1, fout);
		/// Save the ftable
		for (int i = 0; i < 256; i++)
		{
			if (freqtable[i].freq > 0)
			{
				fwrite(&freqtable[i].byte, sizeof(char), 1, fout);
				fwrite(&freqtable[i].freq, sizeof(int), 1, fout);
			}
		}

		buildHuffmanTree(&root, freqtable, existchar);
		CodeTable(root, currCode, 0, table);

		rewind(fin);
		compresss(fin, fout, table, buffsize, progress);

		fclose(fin);
		fclose(fout);
	}
	else if (d) // Decompress
	{
		fin = fopen(FileinPath.c_str(), "rb");
		if (fin == NULL)
		{
			printf("Cannot open input file %s\n");
			return 1;
		}

		printf("Decompressing in progress\n");
		fout = fopen(FileoutPath.c_str(), "wb");
		if (fout == NULL)
		{
			printf("Cannot open output file\n");
			fclose(fin);
			return 1;
		}

		// frequency table
		for (int i = 0; i < 256; i++) {
			freqtable[i].byte = (unsigned char)i;
			freqtable[i].freq = 0;
		}

		///read num of existchar
		fread(&existchar, sizeof(int), 1, fin);
		/// Read ftable from file
		for (int i = 0; i < existchar; i++)
		{
			unsigned char byte;
			unsigned int freq;
			fread(&byte, sizeof(unsigned char), 1, fin);
			fread(&freq, sizeof(unsigned int), 1, fin);
			freqtable[byte].freq = freq;
		}

		buildHuffmanTree(&root, freqtable, existchar);
		decompresss(fin, fout, root, buffsize);

		fclose(fin);
		fclose(fout);
	}

	if (root != NULL)
	{
		free_rec_huffman(root);
	}
	for (int i = 0; i < 256; i++)
	{
		if (table[i].code != NULL)
		{
			free(table[i].code);
			table[i].code = NULL;
		}
	}

	return 0;
}