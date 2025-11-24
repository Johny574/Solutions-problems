def count_substring(string, sub_string):
    c = 0
    for i in range(0, len(string)):
        if (string[i] == sub_string[0]):
            for j in range(0, len(sub_string)):
                if (string[i+j] != sub_string[j]):
                    break
                elif (j == len(sub_string)-1):
                    c+=1

    
    return c


if __name__ == "__main__":
    string = "TestCaseTestCase"
    substring = "CaseT"

    print(count_substring(string, substring))