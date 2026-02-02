

#include <iostream>
#include <string>
#include <vector>
using namespace std;

int main()
{
	vector<string> names;
    string name;
	int numnames;

	cout << "Welcome to the program!" << endl;
	cout << "Enter the number of names you want to input: ";
	cin >> numnames;


	for(int a = 1; a <= numnames; a++)
	{
		cin.ignore();
		cout << "Enter name " << a << ": ";
		getline(cin, name);
		if (name.empty())
		{
			cout << "Please enter a valid name." << endl;
			a--; // Decrement a to repeat the input for the same index
			continue;
		}
		names.push_back(name);
	}

    for (const string& nam : names)
	{
		cout << "Hello there, " << nam << endl;
	}
}


