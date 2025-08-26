// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCMessengerBlockListPacket : IMessage<GCMessengerBlockListPacket>
    {
        private static readonly MessageParser<GCMessengerBlockListPacket> _parser = new MessageParser<GCMessengerBlockListPacket>(() => new GCMessengerBlockListPacket());
        
        public static MessageParser<GCMessengerBlockListPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCMessengerBlockListPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint connected_;
        public uint Connected
        {
            get { return connected_; }
            set { connected_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<Entry> players_ = new Google.Protobuf.Collections.RepeatedField<Entry>();
        public Google.Protobuf.Collections.RepeatedField<Entry> Players { get { return players_; } }

        public GCMessengerBlockListPacket Clone() { return new GCMessengerBlockListPacket(this); }

        public GCMessengerBlockListPacket(GCMessengerBlockListPacket other) : this()
        {
            connected_ = other.connected_;
            name_ = other.name_;
            players_.Add(other.players_);
        }

        public override bool Equals(object other) { return Equals(other as GCMessengerBlockListPacket); }
        
        public bool Equals(GCMessengerBlockListPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCMessengerBlockListPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
