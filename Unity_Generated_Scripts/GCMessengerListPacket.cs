// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCMessengerListPacket : IMessage<GCMessengerListPacket>
    {
        private static readonly MessageParser<GCMessengerListPacket> _parser = new MessageParser<GCMessengerListPacket>(() => new GCMessengerListPacket());
        
        public static MessageParser<GCMessengerListPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCMessengerListPacket() { OnConstruction(); }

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

        public GCMessengerListPacket Clone() { return new GCMessengerListPacket(this); }

        public GCMessengerListPacket(GCMessengerListPacket other) : this()
        {
            connected_ = other.connected_;
            name_ = other.name_;
            players_.Add(other.players_);
        }

        public override bool Equals(object other) { return Equals(other as GCMessengerListPacket); }
        
        public bool Equals(GCMessengerListPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCMessengerListPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
