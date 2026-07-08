A modern desktop application for **file compression and decompression** using the **Huffman Coding algorithm**.

It combines a high-performance **C++ compression engine** with an intuitive **C# Windows Forms GUI**, providing a simple way to compress and decompress files while monitoring progress in real time.


### Features

- Huffman Coding compression
- Huffman decompression
- Windows Forms graphical interface
- Multi-file processing
- Multithreaded execution
- Real-time progress updates
- Adjustable buffer size
- Dark / Light theme
- Custom compressed file extension
- Automatic output file generation

### Technologies
C++ -> Compression Engine 
C# -> Desktop GUI 
Windows Forms -> User Interface 
Visual Studio -> Development Environment 

### Project Architecture

                   +------------------------+
                   |  Windows Forms GUI     |
                   |        (C#)            |
                   +-----------+------------+
                               |
                               |
                     Launches Compression Engine
                               |
                               ▼
                  +---------------------------+
                  |   Huffman Engine (C++)    |
                  +---------------------------+
                               |
            +------------------+------------------+
            |                                     |
      Compression                       Decompression
            |                                     |
      .ece2103 Files                     Original Files


### Huffman Compression Workflow

1. Read input file
2. Generate frequency table
3. Build Huffman Tree
4. Generate Huffman Codes
5. Encode file
6. Save compressed output

For decompression:

1. Read compressed file
2. Reconstruct Huffman Tree
3. Decode bitstream
4. Restore original file


### Project Structure
ByteSquisher
│
│
├── Final_HCProject
│   ├── C++ Source Files
│   ├── Header Files
│   └── Visual Studio Project
│
├── gui
│   ├── Windows Forms Source
│   ├── Resources
│   ├── Properties
│   └── GUI Project
│
├── .sln
├── README.md
├── LICENSE
└── .gitignore


### Screenshots

### Main Interface
<img width="808" height="637" alt="image" src="https://github.com/user-attachments/assets/b1d50be9-2a13-4c80-ba5b-d4b62ccd8772" />


### Compression Process
to compress click on add file ,you can choose (browse) multiple files to be compressed at the same time usnig Multithreading ,then choose buffer size ,then compress


<img width="1517" height="727" alt="image" src="https://github.com/user-attachments/assets/560a9b53-7ef2-440f-ba25-ff3deaee2f05" />



### Decompression Process 
to decompress click on add file ,you can choose (browse) multiple files to be decompressed at the same time usnig Multithreading ,then choose buffer size ,then decompress ,also there is an option to delete  (remove a selected file)


### Building the Project

### Requirements

- Visual Studio 2022
- .NET Framework
- Windows

### Future Improvements

- Drag & Drop support
- Folder compression
- Password-protected archives
- Better compression statistics
- Cross-platform support
- Compression ratio graphs


### Authors ###

Mai Mokbel
