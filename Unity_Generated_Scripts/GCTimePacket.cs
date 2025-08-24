// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCTimePacket : IMessage<GCTimePacket>
    {
        private static readonly MessageParser<GCTimePacket> _parser = new MessageParser<GCTimePacket>(() => new GCTimePacket());
        
        public static MessageParser<GCTimePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCTimePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint time_;
        public uint Time
        {
            get { return time_; }
            set { time_ = value; }
        }

        private uint random_;
        public uint Random
        {
            get { return random_; }
            set { random_ = value; }
        }

        private bool combatzone_;
        public bool Combatzone
        {
            get { return combatzone_; }
            set { combatzone_ = value; }
        }

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        private uint test_server_;
        public uint TestServer
        {
            get { return test_server_; }
            set { test_server_ = value; }
        }

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        private bool coins_;
        public bool Coins
        {
            get { return coins_; }
            set { coins_ = value; }
        }

        public GCTimePacket Clone() { return new GCTimePacket(this); }

        public GCTimePacket(GCTimePacket other) : this()
        {
            time_ = other.time_;
            random_ = other.random_;
            combatzone_ = other.combatzone_;
            channel_ = other.channel_;
            test_server_ = other.test_server_;
            map_index_ = other.map_index_;
            coins_ = other.coins_;
        }

        public override bool Equals(object other) { return Equals(other as GCTimePacket); }
        
        public bool Equals(GCTimePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCTimePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
