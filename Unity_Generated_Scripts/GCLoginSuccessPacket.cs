// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCLoginSuccessPacket : IMessage<GCLoginSuccessPacket>
    {
        private static readonly MessageParser<GCLoginSuccessPacket> _parser = new MessageParser<GCLoginSuccessPacket>(() => new GCLoginSuccessPacket());
        
        public static MessageParser<GCLoginSuccessPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCLoginSuccessPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TSimplePlayer> players_ = new Google.Protobuf.Collections.RepeatedField<TSimplePlayer>();
        public Google.Protobuf.Collections.RepeatedField<TSimplePlayer> Players { get { return players_; } }

        private uint handle_;
        public uint Handle
        {
            get { return handle_; }
            set { handle_ = value; }
        }

        private uint random_key_;
        public uint RandomKey
        {
            get { return random_key_; }
            set { random_key_ = value; }
        }

        public GCLoginSuccessPacket Clone() { return new GCLoginSuccessPacket(this); }

        public GCLoginSuccessPacket(GCLoginSuccessPacket other) : this()
        {
            players_.Add(other.players_);
            handle_ = other.handle_;
            random_key_ = other.random_key_;
        }

        public override bool Equals(object other) { return Equals(other as GCLoginSuccessPacket); }
        
        public bool Equals(GCLoginSuccessPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCLoginSuccessPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
