import React from 'react';
import {SafeAreaView, StatusBar, StyleSheet, Text, View} from 'react-native';
import {NavigationContainer} from '@react-navigation/native';
import {createBottomTabNavigator} from '@react-navigation/bottom-tabs';
import Icon from 'react-native-vector-icons/Ionicons';

// 模拟屏幕组件
function HomeScreen() {
  return (
    <View style={styles.screen}>
      <Text style={styles.title}>六彩APP</Text>
      <Text style={styles.subtitle}>交友社交平台</Text>
      <View style={styles.card}>
        <Text style={styles.cardTitle}>欢迎使用</Text>
        <Text style={styles.cardText}>
          这是一个基于React Native构建的交友社交应用
        </Text>
        <Text style={styles.cardText}>
          功能包括：匹配交友、即时聊天、个人中心、房源共享等
        </Text>
      </View>
    </View>
  );
}

function MatchScreen() {
  return (
    <View style={styles.screen}>
      <Text style={styles.title}>匹配</Text>
      <Text style={styles.subtitle}>发现有趣的人</Text>
      <View style={styles.card}>
        <Text style={styles.cardText}>卡片匹配功能</Text>
        <Text style={styles.cardText}>意图卡发布</Text>
        <Text style={styles.cardText}>智能推荐算法</Text>
      </View>
    </View>
  );
}

function ChatScreen() {
  return (
    <View style={styles.screen}>
      <Text style={styles.title}>聊天</Text>
      <Text style={styles.subtitle}>与匹配的人交流</Text>
      <View style={styles.card}>
        <Text style={styles.cardText}>实时消息</Text>
        <Text style={styles.cardText}>图片分享</Text>
        <Text style={styles.cardText}>语音消息</Text>
      </View>
    </View>
  );
}

function ProfileScreen() {
  return (
    <View style={styles.screen}>
      <Text style={styles.title}>个人中心</Text>
      <Text style={styles.subtitle}>管理你的资料</Text>
      <View style={styles.card}>
        <Text style={styles.cardText}>资料编辑</Text>
        <Text style={styles.cardText}>隐私设置</Text>
        <Text style={styles.cardText}>账号管理</Text>
      </View>
    </View>
  );
}

const Tab = createBottomTabNavigator();

function App(): React.JSX.Element {
  return (
    <NavigationContainer>
      <SafeAreaView style={styles.container}>
        <StatusBar barStyle="dark-content" backgroundColor="#ffffff" />
        <Tab.Navigator
          screenOptions={({route}) => ({
            tabBarIcon: ({focused, color, size}) => {
              let iconName;

              if (route.name === '首页') {
                iconName = focused ? 'home' : 'home-outline';
              } else if (route.name === '匹配') {
                iconName = focused ? 'heart' : 'heart-outline';
              } else if (route.name === '聊天') {
                iconName = focused ? 'chatbubbles' : 'chatbubbles-outline';
              } else if (route.name === '我的') {
                iconName = focused ? 'person' : 'person-outline';
              }

              return <Icon name={iconName} size={size} color={color} />;
            },
            tabBarActiveTintColor: '#6c5ce7',
            tabBarInactiveTintColor: 'gray',
            headerShown: false,
          })}>
          <Tab.Screen name="首页" component={HomeScreen} />
          <Tab.Screen name="匹配" component={MatchScreen} />
          <Tab.Screen name="聊天" component={ChatScreen} />
          <Tab.Screen name="我的" component={ProfileScreen} />
        </Tab.Navigator>
      </SafeAreaView>
    </NavigationContainer>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#f5f5f5',
  },
  screen: {
    flex: 1,
    justifyContent: 'flex-start',
    alignItems: 'center',
    padding: 20,
    backgroundColor: '#f5f5f5',
  },
  title: {
    fontSize: 28,
    fontWeight: 'bold',
    color: '#6c5ce7',
    marginTop: 20,
    marginBottom: 10,
  },
  subtitle: {
    fontSize: 16,
    color: '#666',
    marginBottom: 30,
  },
  card: {
    backgroundColor: 'white',
    borderRadius: 12,
    padding: 20,
    width: '90%',
    shadowColor: '#000',
    shadowOffset: {width: 0, height: 2},
    shadowOpacity: 0.1,
    shadowRadius: 4,
    elevation: 3,
  },
  cardTitle: {
    fontSize: 20,
    fontWeight: 'bold',
    color: '#333',
    marginBottom: 10,
  },
  cardText: {
    fontSize: 16,
    color: '#555',
    marginBottom: 8,
    lineHeight: 22,
  },
});

export default App;