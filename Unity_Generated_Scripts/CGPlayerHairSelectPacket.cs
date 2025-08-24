// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPlayerHairSelectPacket : IMessage<CGPlayerHairSelectPacket>
    {
        private static readonly MessageParser<CGPlayerHairSelectPacket> _parser = new MessageParser<CGPlayerHairSelectPacket>(() => new CGPlayerHairSelectPacket());
        
        public static MessageParser<CGPlayerHairSelectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPlayerHairSelectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private uint hair_vnum_;
        public uint HairVnum
        {
            get { return hair_vnum_; }
            set { hair_vnum_ = value; }
        }

        public CGPlayerHairSelectPacket Clone() { return new CGPlayerHairSelectPacket(this); }

        public CGPlayerHairSelectPacket(CGPlayerHairSelectPacket other) : this()
        {
            index_ = other.index_;
            hair_vnum_ = other.hair_vnum_;
        }

        public override bool Equals(object other) { return Equals(other as CGPlayerHairSelectPacket); }
        
        public bool Equals(CGPlayerHairSelectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPlayerHairSelectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
