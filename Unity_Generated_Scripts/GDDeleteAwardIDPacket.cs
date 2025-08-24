// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDDeleteAwardIDPacket : IMessage<GDDeleteAwardIDPacket>
    {
        private static readonly MessageParser<GDDeleteAwardIDPacket> _parser = new MessageParser<GDDeleteAwardIDPacket>(() => new GDDeleteAwardIDPacket());
        
        public static MessageParser<GDDeleteAwardIDPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDDeleteAwardIDPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        public GDDeleteAwardIDPacket Clone() { return new GDDeleteAwardIDPacket(this); }

        public GDDeleteAwardIDPacket(GDDeleteAwardIDPacket other) : this()
        {
            id_ = other.id_;
        }

        public override bool Equals(object other) { return Equals(other as GDDeleteAwardIDPacket); }
        
        public bool Equals(GDDeleteAwardIDPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDDeleteAwardIDPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
