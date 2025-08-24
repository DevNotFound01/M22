// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGPlayerLoadPacket : IMessage<DGPlayerLoadPacket>
    {
        private static readonly MessageParser<DGPlayerLoadPacket> _parser = new MessageParser<DGPlayerLoadPacket>(() => new DGPlayerLoadPacket());
        
        public static MessageParser<DGPlayerLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGPlayerLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TPlayerTable player_;
        public TPlayerTable Player
        {
            get { return player_; }
            set { player_ = value; }
        }

        public DGPlayerLoadPacket Clone() { return new DGPlayerLoadPacket(this); }

        public DGPlayerLoadPacket(DGPlayerLoadPacket other) : this()
        {
            player_ = other.player_;
        }

        public override bool Equals(object other) { return Equals(other as DGPlayerLoadPacket); }
        
        public bool Equals(DGPlayerLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGPlayerLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
