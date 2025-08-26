// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAttackPacket : IMessage<CGAttackPacket>
    {
        private static readonly MessageParser<CGAttackPacket> _parser = new MessageParser<CGAttackPacket>(() => new CGAttackPacket());
        
        public static MessageParser<CGAttackPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAttackPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint crc_magic_cube_proc_piece_;
        public uint CrcMagicCubeProcPiece
        {
            get { return crc_magic_cube_proc_piece_; }
            set { crc_magic_cube_proc_piece_ = value; }
        }

        private uint crc_magic_cube_file_piece_;
        public uint CrcMagicCubeFilePiece
        {
            get { return crc_magic_cube_file_piece_; }
            set { crc_magic_cube_file_piece_ = value; }
        }

        private uint random_;
        public uint Random
        {
            get { return random_; }
            set { random_ = value; }
        }

        public CGAttackPacket Clone() { return new CGAttackPacket(this); }

        public CGAttackPacket(CGAttackPacket other) : this()
        {
            type_ = other.type_;
            vid_ = other.vid_;
            crc_magic_cube_proc_piece_ = other.crc_magic_cube_proc_piece_;
            crc_magic_cube_file_piece_ = other.crc_magic_cube_file_piece_;
            random_ = other.random_;
        }

        public override bool Equals(object other) { return Equals(other as CGAttackPacket); }
        
        public bool Equals(CGAttackPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAttackPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
