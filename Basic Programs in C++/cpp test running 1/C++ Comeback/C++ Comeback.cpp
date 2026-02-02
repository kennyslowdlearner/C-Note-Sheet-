#include <iostream>
using namespace std;

int main()
{
	int age;

	cout << "Hello Meow" << endl;
	cout << "Enter age: ";
	cin >> age;


	class Human
	{
	private: int age;

		   void Meow()
		   {
			   cout << "Meow Meow is " + age + " years old" << endl;
		   }


	};

	return 0;
}

